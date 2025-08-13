using WebApp.Constants;

namespace WebApp.Services.FileServices;

public class FileHandler : IFileHandler
{
    private readonly string _uploadsRoot;

    public FileHandler(IWebHostEnvironment env)
    {
        _uploadsRoot = Path.Combine(env.WebRootPath, FileConstants.UploadsFolder);
        Directory.CreateDirectory(_uploadsRoot);
    }

    public async Task<string> SaveProfilePicAsync(IFormFile file)
    {
        var uniqueFileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        var filePath = Path.Combine(_uploadsRoot, uniqueFileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/{FileConstants.UploadsFolder}/{uniqueFileName}";
    }

    public Task DeleteProfilePicAsync(string fileUrl)
    {
        var filename = Path.GetFileName(fileUrl);
        var filePath = Path.Combine(_uploadsRoot, filename);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }
}