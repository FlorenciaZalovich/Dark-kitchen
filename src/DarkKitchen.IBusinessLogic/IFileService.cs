namespace DarkKitchen.IBusinessLogic;

public interface IFileService
{
    Task<string> Upload(Stream? content, string? originalFileName, long fileSize);
    void Delete(string fileName);
}
