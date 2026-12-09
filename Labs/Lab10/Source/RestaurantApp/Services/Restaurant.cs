using RestaurantApp.Exceptions;
using RestaurantApp.Models;

namespace RestaurantApp.Services;

public class Restaurant
{
    // Меню: доступ до страви за її номером
    private readonly Dictionary<int, Dish> _menu = new Dictionary<int, Dish>();

    // Усі замовлення ресторану
    private readonly Repository<Order> _orders = new Repository<Order>();

    // Черга кухні: перше прийшло - перше готується (FIFO)
    private readonly Queue<Order> _kitchenQueue = new Queue<Order>();

    public void AddDish(int id, Dish dish)
    {
        _menu[id] = dish;
    }

    public Dish GetDish(int id)
    {
        return _menu[id];
    }

    public IReadOnlyDictionary<int, Dish> Menu
    {
        get { return _menu; }
    }

    public IReadOnlyList<Order> Orders
    {
        get { return _orders.GetAll(); }
    }

    public void PlaceOrder(Order order)
    {
        _orders.Add(order);
        _kitchenQueue.Enqueue(order);
    }

    // Оформлення замовлення: спочатку перевіряємо ВСІ позиції, і лише потім списуємо порції.
    // Тому якщо одна позиція не проходить, жоден залишок не змінюється.
    public void Checkout(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.Items.Count == 0)
            throw new InvalidOperationException($"Замовлення №{order.Number} порожнє.");

        // Скільки порцій кожної страви потрібно
        var needed = order.Items
            .OfType<Dish>()
            .GroupBy(d => d)
            .Select(g => new { Dish = g.Key, Count = g.Count() })
            .ToList();

        // Крок 1: перевірка без змін стану
        foreach (var line in needed)
        {
            if (!line.Dish.IsAvailable || line.Count > line.Dish.PortionsLeft)
            {
                int available = line.Dish.IsAvailable ? line.Dish.PortionsLeft : 0;
                throw new DishNotAvailableException(line.Dish.Name, line.Count, available);
            }
        }

        // Крок 2: усі перевірки пройдено - списуємо
        foreach (var line in needed)
        {
            line.Dish.TakePortions(line.Count);
        }

        PlaceOrder(order);
        order.ChangeStatus(OrderStatus.Cooking);
    }

    // Кухня бере перше замовлення з черги і готує його
    public Order? CookNext()
    {
        if (_kitchenQueue.Count == 0)
            return null;

        Order order = _kitchenQueue.Dequeue();
        order.ChangeStatus(OrderStatus.Ready);
        return order;
    }

    public int QueueLength
    {
        get { return _kitchenQueue.Count; }
    }

    // Добір страв за умовою, яку передають делегатом Predicate<Dish>
    public List<Dish> FindDishes(Predicate<Dish> condition)
    {
        List<Dish> result = new List<Dish>();
        foreach (Dish dish in _menu.Values)
        {
            if (condition(dish))
                result.Add(dish);
        }
        return result;
    }

    // Ітератор: повертає замовлення у потрібному стані по одному, без нового списку
    public IEnumerable<Order> GetOrdersByStatus(OrderStatus status)
    {
        foreach (Order order in _orders.GetAll())
        {
            if (order.Status == status)
                yield return order;
        }
    }
}
