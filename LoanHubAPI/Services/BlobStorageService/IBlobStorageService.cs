public interface IBlobStorageService
{
    string GenerateSasLink(string fileName, TimeSpan validFor);
    Task UploadAsync(string blobName, IFormFile file);
    IAsyncEnumerable<string> ListBlobsAsync();
}
