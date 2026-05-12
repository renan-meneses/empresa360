namespace Empresa360.Domain.Interfaces;

public interface IFileStorage
{
    Task<string> UploadAsync(string bucket, string fileName, Stream fileStream, string contentType, CancellationToken cancellationToken = default);
    Task<Stream?> DownloadAsync(string bucket, string fileName, CancellationToken cancellationToken = default);
    Task DeleteAsync(string bucket, string fileName, CancellationToken cancellationToken = default);
    Task<string> GetUrlAsync(string bucket, string fileName);
}
