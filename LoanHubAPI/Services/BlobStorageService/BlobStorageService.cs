using Azure.Storage.Blobs;
using Azure.Storage.Sas;

public class BlobStorageService : IBlobStorageService
{
    private readonly BlobContainerClient _container;

    public BlobStorageService(string connectionString, string containerName)
    {
        var blobServiceClient = new BlobServiceClient(connectionString);
        _container = blobServiceClient.GetBlobContainerClient(containerName);
    }

    public string GenerateSasLink(string fileName, TimeSpan validFor)
    {
        var blobClient = _container.GetBlobClient(fileName);

        if (!blobClient.CanGenerateSasUri)
            throw new InvalidOperationException("SAS generation not allowed. Check permissions.");

        var sasBuilder = new BlobSasBuilder
        {
            BlobContainerName = _container.Name,
            BlobName = fileName,
            Resource = "b",
            ExpiresOn = DateTimeOffset.UtcNow.Add(validFor)
        };

        sasBuilder.SetPermissions(BlobSasPermissions.Read);

        var sasUri = blobClient.GenerateSasUri(sasBuilder);
        return sasUri.ToString();
    }
    
    public async Task UploadAsync(string blobName, IFormFile file)
    {
        var blobClient = _container.GetBlobClient(blobName);

        using var stream = file.OpenReadStream();
        await blobClient.UploadAsync(stream, overwrite: true);
    }
    
    public async IAsyncEnumerable<string> ListBlobsAsync()
    {
        await foreach (var blobItem in _container.GetBlobsAsync())
        {
            yield return blobItem.Name;
        }
    }


}
