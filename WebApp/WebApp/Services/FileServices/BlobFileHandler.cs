using Azure.Storage.Blobs;

namespace WebApp.Services.FileServices;

public class BlobFileHandler : IFileHandler
{
    private readonly BlobContainerClient _containerClient;

    public BlobFileHandler(IConfiguration configuration)
    {
        var connectionString = Environment.GetEnvironmentVariable("AZURE_STORAGE_CONNECTION_STRING")
            ?? configuration["AzureStorage:ConnectionString"];

        var containerName = configuration["AzureStorage:BlobContainerName"];

        var blobServiceClient = new BlobServiceClient(connectionString);
        _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
        _containerClient.CreateIfNotExists();
    }

    public async Task<string> SaveProfilePicAsync(IFormFile file)
    {
        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        var blobClient = _containerClient.GetBlobClient(fileName);

        using var stream = file.OpenReadStream();
        await blobClient.UploadAsync(stream, overwrite: true);

        return blobClient.Uri.ToString();
    }

    public async Task DeleteProfilePicAsync(string fileUrl)
    {
        if (string.IsNullOrEmpty(fileUrl))
            return;

        var blobName = Path.GetFileName(new Uri(fileUrl).LocalPath);
        var blobClient = _containerClient.GetBlobClient(blobName);

        await blobClient.DeleteIfExistsAsync();
    }
}