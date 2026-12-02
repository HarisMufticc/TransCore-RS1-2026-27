using Market.Infrastructure.Common;
using Microsoft.Extensions.FileProviders;

namespace Market.Tests.FileStorageTests.UnitTests;

public class LocalFileStorageUnitTests
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];

    [Fact]
    public async Task LocalFileStorage_SavesAndDeletesFileInsideUploadsFolder()
    {
        // Arrange
        var webRoot = Directory.CreateTempSubdirectory("market-tests-").FullName;
        var storage = new LocalFileStorage(new TestWebHostEnvironment(webRoot));

        try
        {
            // Act
            var url = await storage.SaveAsync(new MemoryStream(Png), "files", ".png");
            var path = Path.Combine(webRoot, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            var existedAfterSave = File.Exists(path);
            await storage.DeleteAsync(url);

            // Assert
            Assert.StartsWith("/uploads/files/", url);
            Assert.EndsWith(".png", url);
            Assert.True(existedAfterSave);
            Assert.False(File.Exists(path));
        }
        finally
        {
            Directory.Delete(webRoot, recursive: true);
        }
    }

    [Theory]
    [InlineData("/uploads/../appsettings.json")]
    [InlineData("/uploads/files/../../secret.txt")]
    [InlineData("https://example.com/uploads/x.png")]
    [InlineData("/other/x.png")]
    public async Task LocalFileStorage_DeleteOutsideUploadsFolder_IsRejected(string url)
    {
        // Arrange
        var storage = new LocalFileStorage(new TestWebHostEnvironment(Path.GetTempPath()));

        // Act + Assert
        await Assert.ThrowsAsync<ArgumentException>(() => storage.DeleteAsync(url));
    }

    private sealed class TestWebHostEnvironment(string webRootPath) : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = webRootPath;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "Market.Tests";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = webRootPath;
        public string EnvironmentName { get; set; } = "UnitTests";
    }
}
