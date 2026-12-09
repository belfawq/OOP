using RestaurantApp.Models;
using RestaurantApp.Services;

Restaurant restaurant = new Restaurant();
restaurant.AddDish(1, new Dish("Борщ український", "Перші страви", 120.50));
restaurant.AddDish(2, new Dish("Курячий бульйон", "Перші страви", 95.00));
restaurant.AddDish(3, new MainDish("Стейк із лосося", 350.00, 250));
restaurant.AddDish(4, new MainDish("Курка з овочами", 220.00, 300));
restaurant.AddDish(5, new MainDish("Вареники з картоплею", 130.00, 280));
restaurant.AddDish(6, new Dessert("Чізкейк", 140.00, 420));
restaurant.AddDish(7, new Dessert("Тірамісу", 160.00, 380));
restaurant.AddDish(8, new Drink("Узвар", 45.00, 300));
restaurant.AddDish(9, new Drink("Лимонад", 70.00, 400));

List<Dish> menu = restaurant.Menu.Values.ToList();

// 1. Фільтрація і сортування: основні страви до 300 грн, від дешевших до дорожчих
Console.WriteLine("--- Основні страви до 300 грн ---");
var cheapMain = menu
    .Where(d => d.Category == "Основні страви" && d.Price <= 300)
    .OrderBy(d => d.Price)
    .ThenBy(d => d.Name);
foreach (Dish dish in cheapMain)
{
    Console.WriteLine($"{dish.Name} - {dish.Price} грн");
}

// Приклад у запитному синтаксисі: усі страви дорожчі за 130 грн
Console.WriteLine("\n--- Страви дорожчі за 130 грн (запитний синтаксис) ---");
var expensive = from d in menu
                where d.Price > 130
                orderby d.Price descending
                select d.Name;
foreach (string name in expensive)
{
    Console.WriteLine(name);
}

// 2. Проєкція: анонімний тип з назвою, категорією та ціною
Console.WriteLine("\n--- Проєкція меню ---");
var menuView = menu.Select(d => new { d.Name, d.Category, d.Price });
foreach (var item in menuView)
{
    Console.WriteLine($"{item.Category,-15} | {item.Name,-22} | {item.Price} грн");
}

// 3. Групування за категорією: кількість і середня ціна
Console.WriteLine("\n--- Групи за категоріями ---");
var groups = menu
    .GroupBy(d => d.Category)
    .Select(g => new
    {
        Category = g.Key,
        Count = g.Count(),
        AveragePrice = g.Average(d => d.Price)
    });
foreach (var g in groups)
{
    Console.WriteLine($"{g.Category}: {g.Count} шт., середня ціна {g.AveragePrice:F2} грн");
}

// Відкладене виконання і ToList()
Console.WriteLine("\n--- Відкладене виконання ---");
var drinksQuery = menu.Where(d => d is Drink);   // запит ще не виконано
List<Dish> drinksNow = drinksQuery.ToList();     // виконано зараз, результат збережено
menu.Add(new Drink("Компот", 50.00, 300));       // джерело змінилося після створення запиту
Console.WriteLine($"Запит (виконується під час перебору): {drinksQuery.Count()} напої");
Console.WriteLine($"Список після ToList() (знімок): {drinksNow.Count} напої");
