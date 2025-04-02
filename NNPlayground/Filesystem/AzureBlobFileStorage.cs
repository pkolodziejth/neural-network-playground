using Azure;
using Azure.Identity;
using Azure.Storage.Blobs;

namespace NNPlayground.Filesystem;

public class AzureBlobFileStorage : IFileStorage
{
    private const string CONTAINER_NAME = "nn-playground-bs";
    
    private readonly BlobServiceClient _blobServiceClient = new(
        new Uri("https://nnplaygroundsa.blob.core.windows.net"),
        new DefaultAzureCredential());

    private readonly BlobContainerClient _blobContainerClient;

    private readonly Options _options;

    private readonly string _folderName;
    
    public AzureBlobFileStorage(Options options)
    {
        _options = options;
        _folderName = $"{_options.ArtifactsPrefix}{DateTime.Now:yyyy_MM_dd_HH_mm_ss}";
        _blobContainerClient = _blobServiceClient.GetBlobContainerClient(CONTAINER_NAME);
    }
    
    public async Task UploadFileAsync(string filename, Stream fileStream)
    {
        var blob = _blobContainerClient.GetBlobClient($"{_folderName}/{filename}");
        await blob.UploadAsync(fileStream);
    }
}