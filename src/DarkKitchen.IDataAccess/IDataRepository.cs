namespace DarkKitchen.IDataAccess;
public interface IDataRepository<T>
{
    T Add(T entity);
    T? GetById(int id);
    IEnumerable<T> GetAll();
    T Update(T entity);
    void Delete(int id);
    bool Exists(int id);
}
