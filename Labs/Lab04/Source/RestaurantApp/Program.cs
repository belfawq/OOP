using RestaurantApp.Models;

// Страви з ЛР3 (ієрархія Dish -> MainDish, Dessert, Drink)
Dish borscht = new Dish("Борщ український", "Перші страви", 120.50);
MainDish salmon = new MainDish("Стейк із лосося", 350.00, 250);
Dessert cheesecake = new Dessert("Чізкейк", 140.00, 420);
Drink uzvar = new Drink("Узвар", 45.00, 300);

// 1. Поліморфізм через інтерфейс: колекція типу IOrderable
List<IOrderable> items = new List<IOrderable> { borscht, salmon, cheesecake, uzvar };

Console.WriteLine("--- Позиції (через IOrderable) ---");
double sum = 0;
foreach (IOrderable item in items)
{
    Console.WriteLine($"{item.Name} - {item.GetPrice()} грн");
    sum += item.GetPrice();
}
Console.WriteLine($"Загальна вартість усіх позицій: {sum} грн");

// 2. Композиція: замовлення містить відвідувача та страви
Customer customer = new Customer("Ярослав Губарик");
Order order = new Order(1, customer);
order.AddItem(borscht);
order.AddItem(salmon);
order.AddItem(uzvar);

Console.WriteLine("\n--- Замовлення ---");
order.PrintOrder();
