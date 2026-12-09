namespace RestaurantApp.Exceptions;

// Власний виняток: страви немає або замовлено більше порцій, ніж є
public class DishNotAvailableException : Exception
{
    public string DishName { get; }
    public int Requested { get; }
    public int Available { get; }

    public DishNotAvailableException(string dishName, int requested, int available)
        : base($"Страва '{dishName}': замовлено {requested} порц., доступно {available}.")
    {
        DishName = dishName;
        Requested = requested;
        Available = available;
    }
}
