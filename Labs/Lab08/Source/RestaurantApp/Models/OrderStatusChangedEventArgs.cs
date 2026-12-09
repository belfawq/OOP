namespace RestaurantApp.Models;

// Дані, які подія передає підписникам: номер замовлення і новий статус
public class OrderStatusChangedEventArgs : EventArgs
{
    public int OrderNumber { get; }
    public OrderStatus NewStatus { get; }

    public OrderStatusChangedEventArgs(int orderNumber, OrderStatus newStatus)
    {
        OrderNumber = orderNumber;
        NewStatus = newStatus;
    }
}
