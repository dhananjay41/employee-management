using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(e => e.EmployeeCode).IsRequired().HasMaxLength(20);
        builder.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.LastName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(256);
        builder.Property(e => e.Phone).HasMaxLength(20);
        builder.Property(e => e.Designation).HasMaxLength(200);
        builder.Property(e => e.Salary).HasColumnType("decimal(18,2)");
        builder.Property(e => e.JoiningDate).HasColumnType("date");
        builder.Property(e => e.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion(
                v => v.ToString(),
                v => (EmployeeStatus)Enum.Parse(typeof(EmployeeStatus), v)
            )
            .HasDefaultValue(EmployeeStatus.Active);
        builder.Property(e => e.PhotoPath).HasMaxLength(500);
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Property(e => e.CreatedBy).HasMaxLength(100);
        builder.Property(e => e.UpdatedBy).HasMaxLength(100);

        builder.Ignore(e => e.FullName);

        builder.HasIndex(e => e.EmployeeCode).IsUnique().HasDatabaseName("IX_Employees_Code");
        builder.HasIndex(e => e.Email).IsUnique().HasDatabaseName("IX_Employees_Email");
        builder.HasIndex(e => e.DepartmentId).HasDatabaseName("IX_Employees_DepartmentId");
        builder.HasIndex(e => e.ManagerId).HasDatabaseName("IX_Employees_ManagerId");
        builder.HasIndex(e => new { e.LastName, e.FirstName }).HasDatabaseName("IX_Employees_Name");
        builder.HasIndex(e => e.Status).HasDatabaseName("IX_Employees_Status");

        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Manager)
            .WithMany(e => e.DirectReports)
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
    }
}
