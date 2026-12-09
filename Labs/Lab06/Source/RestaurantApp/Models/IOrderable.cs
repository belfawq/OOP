namespace RestaurantApp.Models;

// Інтерфейс (контракт): усе, що можна замовити, має назву і ціну
public interface IOrderable
{
    string Name { get; }
    double GetPrice();
}
