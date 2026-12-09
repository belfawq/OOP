using RestaurantApp.Models;
using RestaurantApp.Services;

MainDish salmon = new MainDish("Стейк із лосося", 350.00, 250);
MainDish chicken = new MainDish("Курка з овочами", 220.00, 300);
Dessert cheesecake = new Dessert("Чізкейк", 140.00, 420);
Dessert tiramisu = new Dessert("Тірамісу", 160.00, 380);
Drink uzvar = new Drink("Узвар", 45.00, 300);

// 1. OperationResult<T>
Console.WriteLine("--- OperationResult<T> ---");
Order order = new Order(1, new Customer("Ярослав Губарик"));
order.AddItem(salmon);
order.AddItem(uzvar);
OperationResult<Order> orderResult = GenericHelpers.PlaceOrder(order);
Console.WriteLine($"{orderResult.IsSuccess}: {orderResult.Message}, сума {orderResult.Value?.GetTotal()} грн");

Order emptyOrder = new Order(2, new Customer("Анастасія Сурженко"));
OperationResult<Order> emptyResult = GenericHelpers.PlaceOrder(emptyOrder);
Console.WriteLine($"{emptyResult.IsSuccess}: {emptyResult.Message}");

chicken.MakeUnavailable();
OperationResult<Dish> cookResult = GenericHelpers.Cook(chicken);
Console.WriteLine($"{cookResult.IsSuccess}: {cookResult.Message}");

// 2. ChooseBy<T, TKey> - тип T і TKey компілятор виводить сам
Console.WriteLine("\n--- ChooseBy ---");
MainDish expensive = GenericHelpers.ChooseBy(salmon, chicken, d => d.Price);
Console.WriteLine($"Дорожча основна страва: {expensive.Name}");
Dessert caloric = GenericHelpers.ChooseBy(cheesecake, tiramisu, d => d.Calories);
Console.WriteLine($"Калорійніший десерт: {caloric.Name}");
Dessert pricier = GenericHelpers.ChooseBy(cheesecake, tiramisu, d => d.Price);
Console.WriteLine($"Дорожчий десерт: {pricier.Name}");

// 3. DescribeDish<T> where T : Dish
Console.WriteLine("\n--- DescribeDish<T> ---");
Console.WriteLine(GenericHelpers.DescribeDish(salmon));
Console.WriteLine(GenericHelpers.DescribeDish(cheesecake));
Console.WriteLine(GenericHelpers.DescribeDish(uzvar));
// GenericHelpers.DescribeDish(new Customer("Іван")); - не скомпілюється, бо Customer не Dish
