using RestaurantApp.Models;

namespace RestaurantApp.Services;

// Підписник: готує повідомлення для кухні, коли змінюється статус замовлення
public class KitchenNotifier
{
    public void Subscribe(Order order)
    {
        order.StatusChanged += OnStatusChanged;
    }

    public void Unsubscribe(Order order)
    {
        order.StatusChanged -= OnStatusChanged;
    }

    private void OnStatusChanged(object? sender, OrderStatusChangedEventArgs e)
    {
        string message = e.NewStatus switch
        {
            OrderStatus.Cooking => "почати готувати",
            OrderStatus.Ready => "готово, віддати офіціанту",
            OrderStatus.Served => "видано відвідувачу",
            _ => "нове замовлення"
        };
        Console.WriteLine($"  [Кухня] Замовлення №{e.OrderNumber}: {e.NewStatus} - {message}");
    }
}
