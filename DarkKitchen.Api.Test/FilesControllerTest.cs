using System.Text;
using DarkKitchen.Api.Controllers;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.Api.Test;

[TestClass]
public class FilesControllerTest
{
    private Mock<IFileService> _fileServiceMock = null!;
    private FilesController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _fileServiceMock = new Mock<IFileService>(MockBehavior.Strict);
        _controller = new FilesController(_fileServiceMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    private static IFormFile CreateFormFile(string fileName, string content = "fake image content")
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };
    }

    [TestMethod]
    public async Task Upload_WithValidJpgFile_ReturnsOkWithUrl()
    {
        var file = CreateFormFile("imagen.jpg");
        _fileServiceMock
            .Setup(s => s.Upload(It.IsAny<Stream>(), "imagen.jpg", It.IsAny<long>()))
            .ReturnsAsync("abc123.jpg");

        var result = await _controller.Upload(file);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public async Task Upload_WithNullFile_ThrowsArgumentException()
    {
        _fileServiceMock
            .Setup(s => s.Upload(null, null, 0))
            .ThrowsAsync(new ArgumentException("No se recibió ningún archivo."));

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _controller.Upload(null!));
    }

    [TestMethod]
    public async Task Upload_WithNonJpgFile_ThrowsArgumentException()
    {
        var file = CreateFormFile("imagen.png");
        _fileServiceMock
            .Setup(s => s.Upload(It.IsAny<Stream>(), "imagen.png", It.IsAny<long>()))
            .ThrowsAsync(new ArgumentException("El archivo debe ser formato JPG."));

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _controller.Upload(file));
    }

    [TestMethod]
    public async Task Upload_WithFileTooLarge_ThrowsArgumentException()
    {
        var largeContent = new string('x', 600 * 1024);
        var file = CreateFormFile("imagen.jpg", largeContent);
        _fileServiceMock
            .Setup(s => s.Upload(It.IsAny<Stream>(), "imagen.jpg", It.IsAny<long>()))
            .ThrowsAsync(new ArgumentException("El archivo no puede superar los 500KB."));

        await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
            _controller.Upload(file));
    }

    [TestMethod]
    public async Task Upload_WithJpegExtension_ReturnsOk()
    {
        var file = CreateFormFile("imagen.jpeg");
        _fileServiceMock
            .Setup(s => s.Upload(It.IsAny<Stream>(), "imagen.jpeg", It.IsAny<long>()))
            .ReturnsAsync("abc123.jpg");

        var result = await _controller.Upload(file);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }
}
