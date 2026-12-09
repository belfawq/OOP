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
