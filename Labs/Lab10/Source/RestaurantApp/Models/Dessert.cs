namespace RestaurantApp.Models;

// Десерт - похідний клас від Dish
public class Dessert : Dish
{
    private int _calories;

    // Калорійність десерту (ккал)
    public int Calories
    {
        get { return _calories; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Калорійність повинна бути більшою за нуль!");
            _calories = value;
        }
    }

    public Dessert(string name, double price, int calories)
        : base(name, "Десерти", price)
    {
        Calories = calories;
    }

    public override string GetDescription()
    {
        return "Десерт: " + base.GetDescription() + $", {Calories} ккал";
    }
}
