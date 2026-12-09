namespace RestaurantApp.Models;

// Напій - похідний клас від Dish
public class Drink : Dish
{
    private int _volume;

    // Об'єм напою в мілілітрах
    public int Volume
    {
        get { return _volume; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Об'єм напою повинен бути більшим за нуль!");
            _volume = value;
        }
    }

    public Drink(string name, double price, int volume)
        : base(name, "Напої", price)
    {
        Volume = volume;
    }

    public override string GetDescription()
    {
        return "Напій: " + base.GetDescription() + $", {Volume} мл";
    }
}
