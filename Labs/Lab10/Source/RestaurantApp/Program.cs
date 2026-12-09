using RestaurantApp.Exceptions;
using RestaurantApp.Models;
using RestaurantApp.Services;

Restaurant restaurant = new Restaurant();
restaurant.AddDish(1, new Dish("Борщ український", "Перші страви", 120.50) { PortionsLeft = 10 });
restaurant.AddDish(2, new MainDish("Стейк із лосося", 350.00, 250) { PortionsLeft = 2 });
restaurant.AddDish(3, new Dessert("Чізкейк", 140.00, 420) { PortionsLeft = 5 });
restaurant.AddDish(4, new Drink("Узвар", 45.00, 300) { PortionsLeft = 20 });

Dish borscht = restaurant.GetDish(1);
Dish salmon = restaurant.GetDish(2);
Dish cheesecake = restaurant.GetDish(3);

// 1. Помилкові аргументи: стандартні винятки
Console.WriteLine("--- Перевірка аргументів ---");
try
{
    borscht.Price = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.ParamName}: {ex.Message}");
}
Console.WriteLine($"Ціна борщу не змінилась: {borscht.Price} грн");

try
{
    Order wrong = new Order(99, new Customer("Тест"));
    wrong.AddItem(borscht, 0);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{ex.ParamName}: {ex.Message}");
}

// 2-3. Оформлення замовлень з межею оброблення помилок
Order order1 = new Order(1, new Customer("Ярослав Губарик"));
order1.AddItem(borscht, 2);
order1.AddItem(salmon, 2);              // граничний випадок: рівно стільки, скільки є

Order order2 = new Order(2, new Customer("Анастасія Сурженко"));
order2.AddItem(cheesecake, 1);
order2.AddItem(salmon, 1);              // лосося вже не залишилось

Order order3 = new Order(3, new Customer("Олег Мельник"));   // порожнє замовлення

Console.WriteLine("\n--- Оформлення замовлень ---");
TryCheckout(restaurant, order1);
TryCheckout(restaurant, order2);
TryCheckout(restaurant, order3);

Console.WriteLine("\n--- Залишки після всіх операцій ---");
foreach (Dish dish in restaurant.Menu.Values)
{
    Console.WriteLine($"{dish.Name}: {dish.PortionsLeft} порц.");
}
Console.WriteLine("Чізкейк не списано, бо замовлення №2 не пройшло повністю.");

static void TryCheckout(Restaurant restaurant, Order order)
{
    try
    {
        restaurant.Checkout(order);
        Console.WriteLine($"Замовлення №{order.Number} оформлено, статус {order.Status}, сума {order.GetTotal()} грн");
    }
    catch (DishNotAvailableException ex)
    {
        Console.WriteLine($"Замовлення №{order.Number} відхилено. {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Замовлення №{order.Number} відхилено. {ex.Message}");
    }
    finally
    {
        // Виконується завжди: і після успіху, і після помилки
        Console.WriteLine($"  Обробку замовлення №{order.Number} завершено.");
    }
}
