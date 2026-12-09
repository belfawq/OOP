using RestaurantApp.Models;
using RestaurantApp.Services;

Restaurant restaurant = new Restaurant();

// Dictionary<int, Dish>: меню з номерами страв
restaurant.AddDish(1, new Dish("Борщ український", "Перші страви", 120.50));
restaurant.AddDish(2, new MainDish("Стейк із лосося", 350.00, 250));
restaurant.AddDish(3, new Dessert("Чізкейк", 140.00, 420));
restaurant.AddDish(4, new Drink("Узвар", 45.00, 300));

Console.WriteLine("--- Меню ---");
foreach (KeyValuePair<int, Dish> pair in restaurant.Menu)
{
    Console.WriteLine($"{pair.Key}. {pair.Value.GetDescription()}");
}

// Замовлення: страви беремо з меню за номером
Order order1 = new Order(1, new Customer("Ярослав Губарик"));
order1.AddItem(restaurant.GetDish(1));
order1.AddItem(restaurant.GetDish(4));

Order order2 = new Order(2, new Customer("Анастасія Сурженко"));
order2.AddItem(restaurant.GetDish(2));
order2.AddItem(restaurant.GetDish(3));

Order order3 = new Order(3, new Customer("Олег Мельник"));
order3.AddItem(restaurant.GetDish(3));

// Queue<Order>: замовлення стають у чергу кухні
restaurant.PlaceOrder(order1);
restaurant.PlaceOrder(order2);
restaurant.PlaceOrder(order3);
Console.WriteLine($"\nУ черзі кухні: {restaurant.QueueLength} замовлення");

// Кухня готує два перших замовлення
Order? cooked = restaurant.CookNext();
Console.WriteLine($"Приготовано замовлення №{cooked?.Number}");
cooked = restaurant.CookNext();
Console.WriteLine($"Приготовано замовлення №{cooked?.Number}");
Console.WriteLine($"У черзі кухні: {restaurant.QueueLength} замовлення");

// Перше замовлення видали відвідувачу
order1.ChangeStatus(OrderStatus.Served);

// IEnumerable<Order> + yield return
foreach (OrderStatus status in new[] { OrderStatus.New, OrderStatus.Ready, OrderStatus.Served })
{
    Console.WriteLine($"\nЗамовлення у стані {status}:");
    foreach (Order order in restaurant.GetOrdersByStatus(status))
    {
        Console.WriteLine($"  №{order.Number} - {order.Customer.Name}, {order.GetTotal()} грн");
    }
}
