using Market.Domain.Entities.Documents;
using System.IO;

namespace Market.Application.Modules.CmrDocuments.Common;

/// <summary>
/// Defines validation rules for uploaded CMR documents.
/// </summary>
public static class CmrFileValidationRules
{
    // Expected binary signatures for supported file formats.
    private static readonly byte[] PdfSignature =
        [0x25, 0x50, 0x44, 0x46, 0x2D];

    private static readonly byte[] JpegSignature =
        [0xFF, 0xD8, 0xFF];

    private static readonly byte[] PngSignature =
        [0x89, 0x50, 0x4E, 0x47,
         0x0D, 0x0A, 0x1A, 0x0A];

    /// <summary>
    /// Validates the original file name and returns
    /// its normalized extension.
    /// </summary>
    public static string GetValidatedExtension(
        string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException(
                "Naziv datoteke je obavezan.");
        }

        if (fileName.Length >
            CmrDocumentEntity.Constraints.OriginalFileNameMaxLength)
        {
            throw new ArgumentException(
                "Naziv datoteke je predugačak.");
        }

        // Reject file names containing directory paths.
        if (fileName.Contains('/') ||
            fileName.Contains('\\') ||
            fileName.Any(char.IsControl))
        {
            throw new ArgumentException(
                "Naziv datoteke nije ispravan.");
        }

        var extension = Path.GetExtension(fileName)
            .ToLowerInvariant();

        if (extension is not
            (".pdf" or ".jpg" or ".jpeg" or ".png"))
        {
            throw new ArgumentException(
                "Dozvoljeni formati su PDF, JPG i PNG.");
        }

        return extension;
    }

    /// <summary>
    /// Validates the uploaded file size.
    /// </summary>
    public static void ValidateFileSize(long fileSize)
    {
        if (fileSize <= 0)
        {
            throw new ArgumentException(
                "Datoteka ne može biti prazna.");
        }

        if (fileSize >
            CmrDocumentEntity.Constraints.MaxFileSizeBytes)
        {
            throw new ArgumentException(
                "Maksimalna veličina datoteke je 10 MB.");
        }
    }

    /// <summary>
    /// Returns the expected content type for
    /// a supported file extension.
    /// </summary>
    public static string GetExpectedContentType(
        string extension)
    {
        return extension switch
        {
            ".pdf" => "application/pdf",

            ".jpg" or ".jpeg" => "image/jpeg",

            ".png" => "image/png",

            _ => throw new ArgumentException(
                "Nepodržani format datoteke.")
        };
    }

    /// <summary>
    /// Checks whether the declared content type
    /// matches the file extension.
    /// </summary>
    public static void ValidateContentType(
        string extension,
        string contentType)
    {
        var expectedContentType =
            GetExpectedContentType(extension);

        if (!string.Equals(
            contentType,
            expectedContentType,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Tip sadržaja ne odgovara formatu datoteke.");
        }
    }

    /// <summary>
    /// Checks format boundaries, without decoding images or parsing PDF objects.
    /// Restores the stream position after inspection.
    /// </summary>
    public static async Task ValidateFileSignatureAsync(
        Stream content,
        string extension,
        CancellationToken ct)
    {
        if (!content.CanRead || !content.CanSeek)
        {
            throw new ArgumentException(
                "Sadržaj datoteke nije moguće provjeriti.");
        }

        var expectedSignature = extension switch
        {
            ".pdf" => PdfSignature,

            ".jpg" or ".jpeg" => JpegSignature,

            ".png" => PngSignature,

            _ => throw new ArgumentException(
                "Nepodržani format datoteke.")
        };

        var originalPosition = content.Position;

        try
        {
            // Inspect the beginning of the file.
            content.Position = 0;

            var buffer = new byte[expectedSignature.Length];

            // Read enough bytes to validate the signature.
            var bytesRead = await content.ReadAtLeastAsync(
                buffer.AsMemory(),
                expectedSignature.Length,
                throwOnEndOfStream: false,
                cancellationToken: ct);

            if (bytesRead != expectedSignature.Length ||
                !buffer.SequenceEqual(expectedSignature) ||
                !await HasValidEndingAsync(content, extension, expectedSignature.Length, ct))
            {
                throw new ArgumentException(
                    "Sadržaj datoteke ne odgovara " +
                    "odabranom formatu.");
            }
        }
        finally
        {
            // Preserve the stream for subsequent storage.
            content.Position = originalPosition;
        }
    }

    private static async Task<bool> HasValidEndingAsync(
        Stream content, string extension, int headerLength, CancellationToken ct)
    {
        var end = content.Length;
        byte[] marker;
        if (extension == ".pdf")
        {
            marker = "%%EOF"u8.ToArray();
            // PDF permits whitespace after the last EOF marker.
            var block = new byte[1024];
            while (end > 0)
            {
                var count = (int)Math.Min(block.Length, end);
                content.Position = end - count;
                if (await content.ReadAtLeastAsync(block.AsMemory(0, count), count, false, ct) != count)
                    return false;

                var index = count;
                while (index > 0 && block[index - 1] is 0 or 9 or 10 or 12 or 13 or 32)
                    index--;

                end -= count - index;
                if (index > 0) break;
            }
        }
        else if (extension == ".png")
        {
            // Empty IEND chunk: length, type and fixed CRC.
            marker = [0, 0, 0, 0, 0x49, 0x45, 0x4E, 0x44, 0xAE, 0x42, 0x60, 0x82];
        }
        else
        {
            marker = [0xFF, 0xD9];
        }

        if (end <= headerLength + marker.Length) return false;

        content.Position = end - marker.Length;
        var tail = new byte[marker.Length];
        return await content.ReadAtLeastAsync(tail, tail.Length, false, ct) == tail.Length
            && tail.SequenceEqual(marker);
    }
}
