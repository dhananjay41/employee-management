namespace EmployeeManagement.Application.Interfaces;

public interface IPhotoService
{
    Task<string> UploadPhotoAsync(Stream fileStream, string fileName);
    Task<bool> DeletePhotoAsync(string publicId);
}
