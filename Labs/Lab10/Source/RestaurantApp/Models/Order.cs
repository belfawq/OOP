namespace RestaurantApp.Models;

// Замовлення. Композиція: замовлення містить відвідувача і список позицій
public class Order
{
    private readonly List<IOrderable> _items = new List<IOrderable>();

    public int Number { get; }
    public Customer Customer { get; }

    // Код замовлення, наприклад ORD-0007
    public string Code
    {
        get { return $"ORD-{Number:D4}"; }
    }

    // Примітка до замовлення необов'язкова (наприклад, "без цибулі")
    public string? Note { get; set; }

    // Стан змінюється лише через метод ChangeStatus
    public OrderStatus Status { get; private set; } = OrderStatus.New;

    // Подія: спрацьовує, коли статус замовлення змінився
    public event EventHandler<OrderStatusChangedEventArgs>? StatusChanged;

    public void ChangeStatus(OrderStatus newStatus)
    {
        if (Status == newStatus)
            return;

        Status = newStatus;
        StatusChanged?.Invoke(this, new OrderStatusChangedEventArgs(Number, newStatus));
    }

    public Order(int number, Customer customer)
    {
        Number = number;
        Customer = customer;
    }

    public void AddItem(IOrderable item)
    {
        _items.Add(item);
    }

    public const int MaxQuantity = 20;

    // Додати кілька порцій однієї страви з перевіркою аргументів
    public void AddItem(Dish dish, int quantity)
    {
        ArgumentNullException.ThrowIfNull(dish);
        if (quantity < 1 || quantity > MaxQuantity)
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, $"Кількість повинна бути від 1 до {MaxQuantity}.");

        for (int i = 0; i < quantity; i++)
        {
            _items.Add(dish);
        }
    }

    // Список лише для читання, щоб ззовні не можна було змінити позиції напряму
    public IReadOnlyList<IOrderable> Items
    {
        get { return _items; }
    }

    // Загальна вартість: кожна позиція сама каже свою ціну через інтерфейс
    public double GetTotal()
    {
        double total = 0;
        foreach (IOrderable item in _items)
        {
            total += item.GetPrice();
        }
        return total;
    }

    public void PrintOrder()
    {
        Console.WriteLine($"Замовлення №{Number} ({Status}), відвідувач: {Customer.Name}");
        foreach (IOrderable item in _items)
        {
            Console.WriteLine($"  - {item.Name}: {item.GetPrice()} грн");
        }
        Console.WriteLine($"  Разом: {GetTotal()} грн");
    }
}
