using RestaurantApp.Models;
using RestaurantApp.Services;

Restaurant restaurant = new Restaurant();
restaurant.AddDish(1, new Dish("Борщ український", "Перші страви", 120.50));
restaurant.AddDish(2, new MainDish("Стейк із лосося", 350.00, 250));
restaurant.AddDish(3, new MainDish("Курка з овочами", 220.00, 300));
restaurant.AddDish(4, new Dessert("Чізкейк", 140.00, 420));
restaurant.AddDish(5, new Drink("Узвар", 45.00, 300));
restaurant.AddDish(6, new Drink("Лимонад", 70.00, 400));
restaurant.GetDish(2).MakeUnavailable();

// 1. Predicate<Dish>: умову добору передаємо як лямбда-вираз
Predicate<Dish> isDrink = d => d.Category == "Напої";
Predicate<Dish> cheap = d => d.Price < 150;
Predicate<Dish> available = d => d.IsAvailable;

PrintDishes("Напої", restaurant.FindDishes(isDrink));
PrintDishes("Дешевше 150 грн", restaurant.FindDishes(cheap));
PrintDishes("Немає в наявності", restaurant.FindDishes(d => !available(d)));

// 3. Лямбда-вираз для підрахунку вартості замовлення
Func<Order, double> calcTotal = o => o.Items.Sum(item => item.GetPrice());

// 2. Подія зміни статусу замовлення і підписник кухні
Order order = new Order(1, new Customer("Ярослав Губарик"));
order.AddItem(restaurant.GetDish(1));
order.AddItem(restaurant.GetDish(3));
order.AddItem(restaurant.GetDish(5));
Console.WriteLine($"\nЗамовлення №{order.Number}, сума (лямбда): {calcTotal(order)} грн");

KitchenNotifier kitchen = new KitchenNotifier();
kitchen.Subscribe(order);

Console.WriteLine("Зміна статусів:");
order.ChangeStatus(OrderStatus.Cooking);
order.ChangeStatus(OrderStatus.Ready);

// Після відписки кухня більше не отримує повідомлень
kitchen.Unsubscribe(order);
order.ChangeStatus(OrderStatus.Served);
Console.WriteLine($"Після відписки статус змінено на {order.Status}, але кухня повідомлення не отримала");

static void PrintDishes(string title, List<Dish> dishes)
{
    Console.WriteLine($"{title}: {string.Join(", ", dishes.Select(d => d.Name))}");
}
