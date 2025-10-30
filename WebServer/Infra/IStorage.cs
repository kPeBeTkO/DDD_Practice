namespace WebServer.Infra;

//Выносим хранение в интерфейс чтобы была возможность в будущем заменить хранение в памяти на хранение в файле или бд
public interface IStorage<T> where T : Entry
{
    List<T> GetAll();
    bool Contains(int id);
    T GetById(int id);
    //Id проставляется хранилищем при сохранении
    T Add(T item);
    void Delete(int id);
}