using System.Text.Json;
using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Importers;
using Moq;

[TestClass]
public class ImporterServiceTest
{
    private ImporterService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _service = new ImporterService("Plugins");
    }

    [TestMethod]
    public void GetImporters_WithNoPlugins_ReturnsEmptyList()
    {
        var service = new ImporterService("NonExistentFolder");

        var result = service.GetImporters();

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetImporters_WithValidPlugin_ReturnsImporters()
    {
        var mockImporter = new Mock<IProductImporter>();
        mockImporter.Setup(i => i.Name).Returns("Mock Importer");

        var service = new ImporterService([mockImporter.Object]);

        var result = service.GetImporters();

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void ImportProducts_WithValidImporter_ReturnsProducts()
    {
        var products = new List<Product>
        {
            new()
            {
                Code = "PROD1",
                Name = "Hamburguesa clasica",
                Description = "Hamburguesa con queso cheddar y papas fritas",
                CommercialLine = CommercialLine.ComboBurgers,
                Category = Category.Fritos,
                Photos = ["foto1.jpg"],
                Price = 250
            }
        };

        var mockImporter = new Mock<IProductImporter>();
        mockImporter.Setup(i => i.Name).Returns("Mock Importer");
        mockImporter.Setup(i => i.ImportProducts(It.IsAny<string>())).Returns(products);

        var service = new ImporterService([mockImporter.Object]);

        var result = service.ImportProducts("Mock Importer", "somefile.json");

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void ImportProducts_WithNonExistingImporter_ThrowsException()
    {
        var service = new ImporterService("NonExistentFolder");

        Assert.ThrowsException<KeyNotFoundException>(() =>
            service.ImportProducts("NonExisting", "somefile.json"));
    }

    [TestMethod]
    public void ImporterService_WithRealPluginFolder_LoadsImporters()
    {
        var tempFolder = Path.Combine(Path.GetTempPath(), "Plugins_Test");
        Directory.CreateDirectory(tempFolder);

        var dllSource = Path.Combine(
            AppContext.BaseDirectory,
            "DarkKitchen.JsonImporter.dll");

        if(File.Exists(dllSource))
        {
            File.Copy(dllSource, Path.Combine(tempFolder, "DarkKitchen.JsonImporter.dll"), true);
            var service = new ImporterService(tempFolder);
            var result = service.GetImporters();
            Assert.IsTrue(result.Any());
        }

        Directory.Delete(tempFolder, true);
    }

    [TestMethod]
    public void JsonProductImporter_ImportProducts_ReturnsProducts()
    {
        var tempFile = Path.GetTempFileName() + ".json";
        File.WriteAllText(tempFile, """
    [
        {
            "code": "PROD00001",
            "name": "Hamburguesa clasica",
            "description": "Hamburguesa con queso cheddar y papas fritas",
            "commercialLine": "ComboBurgers",
            "category": "Fritos",
            "photos": ["foto1.jpg"],
            "price": 250,
            "isActive": true
        }
    ]
    """);

        var service = new ImporterService(
            [new DarkKitchen.JsonImporter.JsonProductImporter()]);

        var result = service.ImportProducts("JSON Importer", tempFile);

        File.Delete(tempFile);
        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void JsonProductImporter_WithInvalidJson_ThrowsException()
    {
        var tempFile = Path.GetTempFileName() + ".json";
        File.WriteAllText(tempFile, "invalid json content");

        var importer = new DarkKitchen.JsonImporter.JsonProductImporter();

        Assert.ThrowsException<JsonException>(() =>
            importer.ImportProducts(tempFile).ToList());

        File.Delete(tempFile);
    }

    [TestMethod]
    public void JsonProductImporter_WithNullJson_ThrowsException()
    {
        var tempFile = Path.GetTempFileName() + ".json";
        File.WriteAllText(tempFile, "null");

        var importer = new DarkKitchen.JsonImporter.JsonProductImporter();

        Assert.ThrowsException<InvalidOperationException>(() =>
            importer.ImportProducts(tempFile).ToList());

        File.Delete(tempFile);
    }
}
