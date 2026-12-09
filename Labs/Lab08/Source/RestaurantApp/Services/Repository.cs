namespace RestaurantApp.Services;

// Узагальнений репозиторій: зберігає об'єкти будь-якого класу
public class Repository<T> where T : class
{
    private readonly List<T> _items = new List<T>();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public bool Remove(T item)
    {
        return _items.Remove(item);
    }

    public IReadOnlyList<T> GetAll()
    {
        return _items;
    }

    public int Count
    {
        get { return _items.Count; }
    }
}
