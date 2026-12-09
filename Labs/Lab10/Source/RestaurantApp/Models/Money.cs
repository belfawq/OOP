namespace RestaurantApp.Models;

// Грошове значення: маленька незмінна структура, порівнюється за значенням
public readonly record struct Money(double Amount)
{
    public override string ToString()
    {
        return $"{Amount} грн";
    }
}
