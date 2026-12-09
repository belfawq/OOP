namespace RestaurantApp.Models;

public class Dish : IOrderable
{
    private string _name = "";
    private string _category = "";
    private double _price;

    public string Name 
    { 
        get { return _name; }
        set 
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Назва страви не може бути порожньою!");
            _name = value;
        }
    }

    public string Category 
    { 
        get { return _category; }
        set 
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Категорія не може бути порожньою!");
            _category = value;
        }
    }

    public double Price 
    { 
        get { return _price; }
        set 
        {
            // Валідація: ціна від 0.01 до 10000 грн
            if (value <= 0 || value > MaxPrice)
                throw new ArgumentOutOfRangeException(nameof(Price), value, $"Ціна повинна бути від 0.01 до {MaxPrice} грн.");
            _price = value;
        }
    }

    public const double MaxPrice = 10000;

    private int _portionsLeft;

    // Скільки порцій залишилось на кухні
    public int PortionsLeft
    {
        get { return _portionsLeft; }
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(PortionsLeft), value, "Кількість порцій не може бути від'ємною.");
            _portionsLeft = value;
        }
    }

    // Списати порції. Перевірка робиться до зміни стану
    public void TakePortions(int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), count, "Кількість повинна бути більшою за нуль.");
        if (count > PortionsLeft)
            throw new InvalidOperationException($"Недостатньо порцій страви '{Name}'.");
        PortionsLeft -= count;
    }

    // Властивість стану. get - публічний (читати можуть всі), set - приватний (змінювати тільки всередині класу)
    public bool IsAvailable { get; private set; }

    public Dish(string name, string category, double price)
    {
        Name = name;
        Category = category;
        Price = price;
        IsAvailable = true; // При створенні страва автоматично доступна
    }

    // Методи керування станом
    public void MakeAvailable()
    {
        IsAvailable = true;
    }

    public void MakeUnavailable()
    {
        IsAvailable = false;
    }

    // Реалізація інтерфейсу IOrderable
    public double GetPrice()
    {
        return Price;
    }

    // Перетворення страви на незмінне зведення
    public MenuItemSnapshot ToSnapshot(string? note = null)
    {
        return new MenuItemSnapshot(Name, Category, new Money(Price), IsAvailable, note);
    }

    // Віртуальний метод: похідні класи можуть перевизначити його через override
    public virtual string GetDescription()
    {
        string status = IsAvailable ? "доступно" : "немає в наявності";
        return $"{Name} ({Category}) - {Price} грн, {status}";
    }
}