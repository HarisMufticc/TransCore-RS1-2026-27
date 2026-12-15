using Market.Application.Abstractions;
using Market.Domain.Entities.Documents;
using Microsoft.Extensions.Hosting;

namespace Market.Infrastructure.Common;

/// <summary>
/// Provides private file system storage for CMR documents.
/// Files are stored outside the public web root and are
/// accessible only through authorized application operations.
/// </summary>
public class CmrFileStorage : ICmrFileStorage
{
    private readonly string _rootPath;

    public CmrFileStorage(IHostEnvironment environment)
    {
        // Store CMR documents outside wwwroot to prevent public access.
        _rootPath = Path.Combine(
            environment.ContentRootPath,
            "PrivateStorage",
            "Cmr");
    }

    /// <summary>
    /// Saves a CMR document using a generated storage key
    /// and returns its unique identifier.
    /// </summary>
    public async Task<string> SaveAsync(
        Stream content,
        string fileExtension,
        CancellationToken ct)
    {
        fileExtension = fileExtension.ToLowerInvariant();

        if (fileExtension is not (".pdf" or ".jpg" or ".jpeg" or ".png"))
        {
            throw new ArgumentException(
                "Unsupported file extension.");
        }

        // Ensure that the private storage directory exists.
        Directory.CreateDirectory(_rootPath);

        // Generate a unique file name to prevent naming collisions.
        var storageKey =
            $"{Guid.NewGuid():N}{fileExtension}";

        var filePath = GetFilePath(storageKey);

        var fileCreated = false;

        try
        {
            // Create a new file without overwriting existing documents.
            await using var fileStream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);

            fileCreated = true;

            var buffer = new byte[81920];
            long totalBytes = 0;

            int bytesRead;

            // Process the file in chunks instead of loading it
            // entirely into memory.
            while ((bytesRead = await content.ReadAsync(
                buffer.AsMemory(), ct)) > 0)
            {
                totalBytes += bytesRead;

                // Enforce the actual file size limit during storage.
                if (totalBytes >
                    CmrDocumentEntity.Constraints.MaxFileSizeBytes)
                {
                    throw new InvalidDataException(
                        "File exceeds the maximum allowed size.");
                }

                await fileStream.WriteAsync(
                    buffer.AsMemory(0, bytesRead), ct);
            }

            if (totalBytes == 0)
            {
                throw new InvalidDataException(
                    "File cannot be empty.");
            }

            return storageKey;
        }
        catch
        {
            // Remove incomplete files if the storage operation fails.
            if (fileCreated)
            {
                File.Delete(filePath);
            }

            throw;
        }
    }

    /// <summary>
    /// Opens a stored CMR document for reading.
    /// Access authorization must be performed by the application layer.
    /// The caller is responsible for disposing the returned stream.
    /// </summary>
    public Task<Stream> OpenReadAsync(
        string storageKey,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var filePath = GetFilePath(storageKey);

        Stream stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true);

        return Task.FromResult(stream);
    }

    /// <summary>
    /// Removes a stored file when cleanup is required,
    /// such as after a failed database operation.
    /// </summary>
    public Task DeleteAsync(
        string storageKey,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var filePath = GetFilePath(storageKey);

        File.Delete(filePath);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Validates the storage key and resolves its physical file path.
    /// Prevents access to files outside the designated storage directory.
    /// </summary>
    private string GetFilePath(string storageKey)
    {
        // Reject empty keys and keys containing directory paths.
        if (string.IsNullOrWhiteSpace(storageKey) ||
            storageKey != Path.GetFileName(storageKey))
        {
            throw new ArgumentException(
                "Invalid storage key.");
        }

        var extension = Path.GetExtension(storageKey);
        var fileName = Path.GetFileNameWithoutExtension(storageKey);

        // Accept only generated GUID file names with supported extensions.
        if (!Guid.TryParseExact(fileName, "N", out _) ||
            extension is not (".pdf" or ".jpg" or ".jpeg" or ".png"))
        {
            throw new ArgumentException(
                "Invalid storage key.");
        }

        return Path.Combine(_rootPath, storageKey);
    }
}