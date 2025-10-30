namespace WebServer.Infra;

public class MemoryStorage<TEntry> : IStorage<TEntry> where TEntry : Entry
{
    private int counter;
    private readonly Dictionary<int, TEntry>  entries = new Dictionary<int, TEntry>();
    public List<TEntry> GetAll()
    {
        return entries.Values.ToList();
    }

    public bool Contains(int id)
    {
        return entries.ContainsKey(id);
    }

    public TEntry GetById(int id)
    {
        return entries[id];
    }

    public TEntry Add(TEntry item)
    {
        item.Id = counter++;
        entries[item.Id] = item;
        return item;
    }

    public void Delete(int id)
    {
        entries.Remove(id);
    }
}