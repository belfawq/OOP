using RestaurantApp.Models;

// Відвідувачі ресторану
Customer customer1 = new Customer("Ярослав Губарик");
Customer customer2 = new Customer("Анастасія Сурженко");

Console.WriteLine("--- Відвідувачі ---");
Console.WriteLine(customer1.Name);
Console.WriteLine(customer2.Name);

// Поліморфне меню: список має тип List<Dish>, але в ньому лежать різні види страв
List<Dish> menu = new List<Dish>
{
    new Dish("Борщ український", "Перші страви", 120.50),
    new MainDish("Стейк із лосося", 350.00, 250),
    new Dessert("Чізкейк", 140.00, 420),
    new Drink("Узвар", 45.00, 300)
};

// Лосось закінчився - змінюємо стан страви (з ЛР2)
menu[1].MakeUnavailable();

Console.WriteLine("\n--- Меню ресторану ---");
foreach (Dish dish in menu)
{
    // Викликається GetDescription() того класу, яким об'єкт є насправді
    Console.WriteLine(dish.GetDescription());
}

// Перевірка валідації в похідному класі
Console.WriteLine("\n[Тест] Спроба створити напій з об'ємом 0 мл...");
try
{
    Drink badDrink = new Drink("Кава", 60.00, 0);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"ПОМИЛКА ВАЛІДАЦІЇ: {ex.Message}");
}
