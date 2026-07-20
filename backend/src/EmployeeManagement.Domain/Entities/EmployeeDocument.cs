namespace EmployeeManagement.Domain.Entities;

/// <summary>
/// Represents a document uploaded for an employee.
/// </summary>
public class EmployeeDocument
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public string? UploadedBy { get; set; }

    // Navigation properties
    public virtual Employee Employee { get; set; } = null!;
}
