using Empresa360.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Empresa360.Infra.Storage.Services;

public class StorageService : IFileStorage
{
    private readonly string _basePath;

    public StorageService(IConfiguration configuration)
    {
        _basePath = configuration["Storage:BasePath"] ?? "./storage";
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> UploadAsync(string bucket, string fileName, Stream fileStream, string contentType, CancellationToken cancellationToken = default)
    {
        var dir = Path.Combine(_basePath, bucket);
        Directory.CreateDirectory(dir);
        var fullPath = Path.Combine(dir, fileName);

        await using var fs = new FileStream(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(fs, cancellationToken);

        return fullPath;
    }

    public Task<Stream?> DownloadAsync(string bucket, string fileName, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, bucket, fileName);
        if (!File.Exists(fullPath))
            return Task.FromResult<Stream?>(null);

        return Task.FromResult<Stream?>(new FileStream(fullPath, FileMode.Open));
    }

    public Task DeleteAsync(string bucket, string fileName, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, bucket, fileName);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public Task<string> GetUrlAsync(string bucket, string fileName)
    {
        var fullPath = Path.Combine(_basePath, bucket, fileName);
        return Task.FromResult(fullPath);
    }
}
