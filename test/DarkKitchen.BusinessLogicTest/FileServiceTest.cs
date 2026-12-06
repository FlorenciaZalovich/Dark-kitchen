using DarkKitchen.BusinessLogic.Services;

[TestClass]
public class FileServiceTest
{
    private string _tempFolder = null!;
    private FileService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _tempFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        _service = new FileService(_tempFolder);
    }

    [TestCleanup]
    public void Cleanup()
    {
        if(Directory.Exists(_tempFolder))
        {
            Directory.Delete(_tempFolder, true);
        }
    }

    [TestMethod]
    public void Constructor_CreatesDirectoryIfNotExists()
    {
        var newFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Assert.IsFalse(Directory.Exists(newFolder));

        _ = new FileService(newFolder);

        Assert.IsTrue(Directory.Exists(newFolder));
        if(Directory.Exists(newFolder))
        {
            Directory.Delete(newFolder, true);
        }
    }

    [TestMethod]
    public async Task Upload_WithValidJpg_ReturnsFileName()
    {
        var content = new MemoryStream(new byte[1024]);

        var result = await _service.Upload(content, "photo.jpg", 1024);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.EndsWith(".jpg"));
    }

    [TestMethod]
    public async Task Upload_WithValidJpeg_ReturnsFileName()
    {
        var content = new MemoryStream(new byte[1024]);

        var result = await _service.Upload(content, "photo.jpeg", 1024);

        Assert.IsNotNull(result);
        Assert.IsTrue(result.EndsWith(".jpg"));
    }

    [TestMethod]
    public async Task Upload_WithNullContent_ThrowsException()
    {
        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _service.Upload(null, "photo.jpg", 1024));
    }

    [TestMethod]
    public async Task Upload_WithZeroFileSize_ThrowsException()
    {
        var content = new MemoryStream(new byte[1024]);

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _service.Upload(content, "photo.jpg", 0));
    }

    [TestMethod]
    public async Task Upload_WithNullFileName_ThrowsException()
    {
        var content = new MemoryStream(new byte[1024]);

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _service.Upload(content, null, 1024));
    }

    [TestMethod]
    public async Task Upload_WithNonJpgExtension_ThrowsException()
    {
        var content = new MemoryStream(new byte[1024]);

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _service.Upload(content, "photo.png", 1024));
    }

    [TestMethod]
    public async Task Upload_WithFileTooLarge_ThrowsException()
    {
        var content = new MemoryStream(new byte[1024]);
        var tooLarge = (500 * 1024) + 1;

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _service.Upload(content, "photo.jpg", tooLarge));
    }

    [TestMethod]
    public void Delete_WithValidFile_DeletesFile()
    {
        var fileName = "testfile.jpg";
        File.WriteAllBytes(Path.Combine(_tempFolder, fileName), new byte[1024]);

        _service.Delete(fileName);

        Assert.IsFalse(File.Exists(Path.Combine(_tempFolder, fileName)));
    }

    [TestMethod]
    public void Delete_WithEmptyFileName_ThrowsException()
    {
        Assert.ThrowsException<ArgumentException>(() => _service.Delete(string.Empty));
    }

    [TestMethod]
    public void Delete_WithWhitespaceFileName_ThrowsException()
    {
        Assert.ThrowsException<ArgumentException>(() => _service.Delete("   "));
    }

    [TestMethod]
    public void Delete_WithNonExistingFile_ThrowsException()
    {
        Assert.ThrowsException<KeyNotFoundException>(() => _service.Delete("nonexistent.jpg"));
    }
}
