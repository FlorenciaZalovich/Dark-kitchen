using DarkKitchen.IBusinessLogic;

namespace DarkKitchen.BusinessLogic.Services;

public class FileService : IFileService
{
    private readonly string _uploadsFolder;

    public FileService(string uploadsFolder)
    {
        if(!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        _uploadsFolder = uploadsFolder;
    }

    public async Task<string> Upload(Stream? content, string? originalFileName, long fileSize)
    {
        if(content == null || fileSize == 0 || string.IsNullOrEmpty(originalFileName))
        {
            throw new ArgumentException("No se recibió ningún archivo.");
        }

        if(!originalFileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
            !originalFileName.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("El archivo debe ser formato JPG.");
        }

        if(fileSize > 500 * 1024)
        {
            throw new ArgumentException("El archivo no puede superar los 500KB.");
        }

        var fileName = $"{Guid.NewGuid()}.jpg";
        var filePath = Path.Combine(_uploadsFolder, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await content.CopyToAsync(stream);

        return fileName;
    }

    public void Delete(string fileName)
    {
        if(string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("El nombre del archivo no puede estar vacío.");
        }

        var filePath = Path.Combine(_uploadsFolder, fileName);

        if(!File.Exists(filePath))
        {
            throw new KeyNotFoundException("Archivo no encontrado.");
        }

        File.Delete(filePath);
    }
}
