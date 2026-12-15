using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Market.Application.Abstractions;

public interface ICmrFileStorage
{
    Task<string> SaveAsync(
        Stream content,
        string fileExtension,
        CancellationToken ct);

    Task<Stream> OpenReadAsync(
        string storageKey,
        CancellationToken ct);

    Task DeleteAsync(
        string storageKey,
        CancellationToken ct);
}