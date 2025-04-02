namespace NNPlayground.Filesystem;

public class NullFileStorage : IFileStorage
{
    public Task UploadFileAsync(string filename, Stream fileStream)
    {
        return Task.CompletedTask;
    }
}