namespace Containers;

public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _storage = new Dictionary<int, T>();

    public void Add(T item)
    {
        if (_storage.ContainsKey(item.Id))
            throw new InvalidOperationException("An item with the same Id already exists.");
        _storage.Add(item.Id, item);
    }

    public bool Remove(int id)
    {
        return _storage.Remove(id);
    }

    public T? GetById(int id)
    {
        _storage.TryGetValue(id, out T? item);
        return item;
    }

    public IReadOnlyList<T> GetAll()
    {
        return new List<T>(_storage.Values);
    }

    public int Count => _storage.Count;

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        var result = new List<T>();
        foreach (T item in _storage.Values)
        {
            if (predicate(item))
                result.Add(item);
        }
        return result;
    }
}