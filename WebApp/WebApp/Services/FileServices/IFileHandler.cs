namespace WebApp.Services.FileServices;

public interface IFileHandler
{
    Task<string> SaveProfilePicAsync(IFormFile file);
    Task DeleteProfilePicAsync(string fileUrl);
}