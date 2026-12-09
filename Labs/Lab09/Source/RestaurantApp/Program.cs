using RestaurantApp.Models;
using RestaurantApp.Services;

MainDish salmon = new MainDish("Стейк із лосося", 350.00, 250) { SideDish = "рис" };
MainDish chicken = new MainDish("Курка з овочами", 220.00, 300);   // гарніру немає (null)
Dessert cheesecake = new Dessert("Чізкейк", 140.00, 420);
Dessert sorbet = new Dessert("Сорбет", 90.00, 150);
Drink uzvar = new Drink("Узвар", 45.00, 300);
sorbet.MakeUnavailable();

List<Dish> menu = new List<Dish> { salmon, chicken, cheesecake, sorbet, uzvar };

// 1. record і record struct
Console.WriteLine("--- Зведення страв (record) ---");
MenuItemSnapshot snap = salmon.ToSnapshot("фірмова страва");
Console.WriteLine(snap);

MenuItemSnapshot discounted = snap with { Price = new Money(300) };  // копія зі зміненою ціною
Console.WriteLine(discounted);
Console.WriteLine($"Оригінал не змінився: {snap.Price}");
Console.WriteLine($"Порівняння за значенням: {new Money(45) == new Money(45)}");

// 2. nullable: гарнір і примітка до замовлення
Console.WriteLine("\n--- Необов'язкові дані (nullable) ---");
Console.WriteLine(salmon.GetDescription());
Console.WriteLine(chicken.GetDescription());

Order order1 = new Order(7, new Customer("Ярослав Губарик")) { Note = "без цибулі" };
Order order2 = new Order(12, new Customer("Анастасія Сурженко"));    // Note = null
Console.WriteLine($"{order1.Code}: {MenuAnalyzer.NoteText(order1.Note)}");
Console.WriteLine($"{order2.Code}: {MenuAnalyzer.NoteText(order2.Note)}");
Console.WriteLine($"Довжина примітки {order2.Code}: {order2.Note?.Length ?? 0}");

// 3. pattern matching і діапазони
Console.WriteLine("\n--- Класифікація (pattern matching) ---");
foreach (Dish dish in menu)
{
    MenuItemSnapshot s = dish.ToSnapshot();
    Console.WriteLine($"{s.Name}: {MenuAnalyzer.Classify(dish)}, ціна {MenuAnalyzer.PriceLevel(s.Price)}");
}

Console.WriteLine("\n--- Аналіз коду замовлення (діапазони) ---");
Console.WriteLine(MenuAnalyzer.DescribeCode(order1.Code));
Console.WriteLine(MenuAnalyzer.DescribeCode("AB"));   // граничний випадок: короткий рядок
