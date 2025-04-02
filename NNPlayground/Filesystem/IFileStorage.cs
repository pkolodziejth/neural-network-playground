namespace NNPlayground.Filesystem;

public interface IFileStorage
{
    Task UploadFileAsync(string filename, Stream fileStream);
}