using System.Text;
using DarkKitchen.Api.Controllers;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Importers;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.Api.Test;

[TestClass]
public class ImporterControllerTest
{
    private Mock<IImporterService> _importerServiceMock = null!;
    private ImporterController _controller = null!;

    private static User GetValidUser() => new()
    {
        Id = 1,
        Name = "Admin",
        Surname = "User",
        Email = "admin@test.com",
        Password = "Pass@19283746A!",
        Phone = "+59891234567"
    };

    [TestInitialize]
    public void Setup()
    {
        _importerServiceMock = new Mock<IImporterService>(MockBehavior.Strict);
        _controller = new ImporterController(_importerServiceMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.HttpContext.Items["user"] = GetValidUser();
    }

    [TestMethod]
    public void GetImporters_ReturnsOkWithList()
    {
        var mockImporter = new Mock<IProductImporter>();
        mockImporter.Setup(i => i.Name).Returns("JSON Importer");
        _importerServiceMock.Setup(s => s.GetImporters()).Returns([mockImporter.Object]);

        var result = _controller.GetImporters();

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetImporters_WithNoImporters_ReturnsEmptyList()
    {
        _importerServiceMock.Setup(s => s.GetImporters()).Returns([]);

        var result = _controller.GetImporters();

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void ImportProducts_WithValidFile_ReturnsOk()
    {
        var fileMock = new Mock<IFormFile>();
        var stream = new MemoryStream(Encoding.UTF8.GetBytes("[]"));
        fileMock.Setup(f => f.OpenReadStream()).Returns(stream);
        fileMock.Setup(f => f.FileName).Returns("products.json");
        fileMock.Setup(f => f.Length).Returns(stream.Length);

        _importerServiceMock
            .Setup(s => s.ImportAndSave("JSON Importer", It.IsAny<Stream>(), It.IsAny<string>()))
            .Returns(1);

        var result = _controller.ImportProducts("JSON Importer", fileMock.Object);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void ImportProducts_WithNonExistingImporter_ThrowsException()
    {
        var fileMock = new Mock<IFormFile>();
        var stream = new MemoryStream(Encoding.UTF8.GetBytes("[]"));
        fileMock.Setup(f => f.OpenReadStream()).Returns(stream);
        fileMock.Setup(f => f.FileName).Returns("products.json");
        fileMock.Setup(f => f.Length).Returns(stream.Length);

        _importerServiceMock
            .Setup(s => s.ImportAndSave("NonExisting", It.IsAny<Stream>(), It.IsAny<string>()))
            .Throws(new KeyNotFoundException("Importer 'NonExisting' not found."));

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _controller.ImportProducts("NonExisting", fileMock.Object));
    }
}
