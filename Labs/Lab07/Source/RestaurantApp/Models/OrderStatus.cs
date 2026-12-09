namespace RestaurantApp.Models;

// Стан замовлення
public enum OrderStatus
{
    New,       // Нове
    Cooking,   // Готується
    Ready,     // Готове
    Served     // Видане
}
