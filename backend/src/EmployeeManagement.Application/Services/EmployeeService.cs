using AutoMapper;
using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.DTOs.Employee;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;

namespace EmployeeManagement.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAuditService _auditService;
    private readonly ILogger<EmployeeService> _logger;
    private readonly IPhotoService _photoService;

    public EmployeeService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IAuditService auditService,
        ILogger<EmployeeService> logger,
        IPhotoService photoService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _auditService = auditService;
        _logger = logger;
        _photoService = photoService;
    }

    public async Task<EmployeeDto> GetByIdAsync(Guid id)
    {
        var employee = await _unitOfWork.Employees.GetByIdWithDetailsAsync(id);
        if (employee == null)
            throw new KeyNotFoundException($"Employee with ID {id} not found.");

        return _mapper.Map<EmployeeDto>(employee);
    }

    public async Task<PaginatedResult<EmployeeDto>> GetPaginatedAsync(PaginationRequest request, Guid? departmentId, string? status)
    {
        var paginatedEmployees = await _unitOfWork.Employees.GetPaginatedAsync(request, departmentId, status);
        
        return new PaginatedResult<EmployeeDto>
        {
            Items = _mapper.Map<List<EmployeeDto>>(paginatedEmployees.Items),
            TotalCount = paginatedEmployees.TotalCount,
            PageNumber = paginatedEmployees.PageNumber,
            PageSize = paginatedEmployees.PageSize
        };
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, string? createdBy, string? ipAddress)
    {
        // Check duplicate code
        var existingCode = await _unitOfWork.Employees.GetByCodeAsync(dto.EmployeeCode.Trim());
        if (existingCode != null)
            throw new ArgumentException($"Employee code '{dto.EmployeeCode}' is already in use.");

        // Check duplicate email
        var existingEmail = await _unitOfWork.Employees.GetByEmailAsync(dto.Email.Trim());
        if (existingEmail != null)
            throw new ArgumentException($"Email '{dto.Email}' is already in use.");

        // Validate department
        var department = await _unitOfWork.Departments.GetByIdAsync(dto.DepartmentId);
        if (department == null)
            throw new ArgumentException($"Department with ID {dto.DepartmentId} not found.");
        if (!department.IsActive)
            throw new InvalidOperationException("Cannot assign employee to an inactive department.");

        var employee = _mapper.Map<Employee>(dto);
        employee.CreatedAt = DateTime.UtcNow;
        employee.CreatedBy = createdBy;
        employee.Status = EmployeeStatus.Active;

        await _unitOfWork.Employees.AddAsync(employee);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null, 
            "Create",
            "Employee",
            employee.Id.ToString(),
            null,
            dto,
            ipAddress);

        return await GetByIdAsync(employee.Id);
    }

    public async Task<EmployeeDto> UpdateAsync(UpdateEmployeeDto dto, string? updatedBy, string? ipAddress)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(dto.Id);
        if (employee == null)
            throw new KeyNotFoundException($"Employee with ID {dto.Id} not found.");

        // Validate department
        var department = await _unitOfWork.Departments.GetByIdAsync(dto.DepartmentId);
        if (department == null)
            throw new ArgumentException($"Department with ID {dto.DepartmentId} not found.");

        var oldValues = new 
        { 
            employee.FirstName, 
            employee.LastName, 
            employee.Phone, 
            employee.DepartmentId, 
            employee.Designation, 
            employee.Salary, 
            employee.ManagerId,
            employee.Status
        };

        _mapper.Map(dto, employee);
        employee.UpdatedAt = DateTime.UtcNow;
        employee.UpdatedBy = updatedBy;

        _unitOfWork.Employees.Update(employee);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null,
            "Update",
            "Employee",
            employee.Id.ToString(),
            oldValues,
            dto,
            ipAddress);

        return await GetByIdAsync(employee.Id);
    }

    public async Task DeleteAsync(Guid id, string? deletedBy, string? ipAddress)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id);
        if (employee == null)
            throw new KeyNotFoundException($"Employee with ID {id} not found.");

        _unitOfWork.Employees.Remove(employee);
        await _unitOfWork.SaveChangesAsync();

        await _auditService.LogAsync(
            null,
            "Delete",
            "Employee",
            id.ToString(),
            new { employee.EmployeeCode, employee.Email },
            null,
            ipAddress);
    }

    public async Task<string> UploadPhotoAsync(Guid id, Stream fileStream, string fileName, string contentType)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id);
        if (employee == null)
            throw new KeyNotFoundException($"Employee with ID {id} not found.");

        // Upload to Cloudinary
        var photoUrl = await _photoService.UploadPhotoAsync(fileStream, fileName);
        
        employee.PhotoPath = photoUrl;
        employee.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Employees.Update(employee);
        await _unitOfWork.SaveChangesAsync();

        return photoUrl;
    }

    public async Task<byte[]> ExportToExcelAsync(Guid? departmentId, string? status)
    {
        var request = new PaginationRequest { PageNumber = 1, PageSize = int.MaxValue };
        var employeesResult = await _unitOfWork.Employees.GetPaginatedAsync(request, departmentId, status);
        var employees = employeesResult.Items.ToList();

        using var workbook = new ClosedXML.Excel.XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Employees");

        worksheet.Cell(1, 1).Value = "Code";
        worksheet.Cell(1, 2).Value = "Name";
        worksheet.Cell(1, 3).Value = "Email";
        worksheet.Cell(1, 4).Value = "Phone";
        worksheet.Cell(1, 5).Value = "Department";
        worksheet.Cell(1, 6).Value = "Designation";
        worksheet.Cell(1, 7).Value = "Salary";
        worksheet.Cell(1, 8).Value = "Joining Date";
        worksheet.Cell(1, 9).Value = "Status";

        worksheet.Range("A1:I1").Style.Font.Bold = true;
        worksheet.Range("A1:I1").Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;

        for (int i = 0; i < employees.Count; i++)
        {
            var emp = employees[i];
            int row = i + 2;
            worksheet.Cell(row, 1).Value = emp.EmployeeCode;
            worksheet.Cell(row, 2).Value = emp.FullName;
            worksheet.Cell(row, 3).Value = emp.Email;
            worksheet.Cell(row, 4).Value = emp.Phone ?? "";
            worksheet.Cell(row, 5).Value = emp.Department?.Name ?? "";
            worksheet.Cell(row, 6).Value = emp.Designation ?? "";
            worksheet.Cell(row, 7).Value = emp.Salary;
            worksheet.Cell(row, 8).Value = emp.JoiningDate.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 9).Value = emp.Status.ToString();
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportToPdfAsync(Guid id)
    {
        var employee = await _unitOfWork.Employees.GetByIdWithDetailsAsync(id);
        if (employee == null)
            throw new KeyNotFoundException($"Employee with ID {id} not found.");

        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

        var document = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(QuestPDF.Helpers.PageSizes.A4);
                page.Margin(2, QuestPDF.Infrastructure.Unit.Centimetre);
                page.PageColor(QuestPDF.Helpers.Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Text("Employee Profile").SemiBold().FontSize(20).FontColor(QuestPDF.Helpers.Colors.Blue.Darken2);

                page.Content().PaddingVertical(1, QuestPDF.Infrastructure.Unit.Centimetre).Column(col =>
                {
                    col.Item().Text($"Name: {employee.FullName}").FontSize(14);
                    col.Item().Text($"Code: {employee.EmployeeCode}");
                    col.Item().Text($"Email: {employee.Email}");
                    col.Item().Text($"Phone: {employee.Phone ?? "N/A"}");
                    col.Item().Text($"Department: {employee.Department?.Name}");
                    col.Item().Text($"Designation: {employee.Designation}");
                    col.Item().Text($"Joining Date: {employee.JoiningDate:yyyy-MM-dd}");
                    col.Item().Text($"Status: {employee.Status}");
                    col.Item().Text($"Salary: {employee.Salary:C}");
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                });
            });
        });

        return document.GeneratePdf();
    }
}
