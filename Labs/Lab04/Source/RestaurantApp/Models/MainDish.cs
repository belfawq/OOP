namespace RestaurantApp.Models;

// Основна страва - похідний клас від Dish
public class MainDish : Dish
{
    private int _weight;

    // Вага порції в грамах
    public int Weight
    {
        get { return _weight; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Вага порції повинна бути більшою за нуль!");
            _weight = value;
        }
    }

    // base(...) викликає конструктор базового класу Dish
    public MainDish(string name, double price, int weight)
        : base(name, "Основні страви", price)
    {
        Weight = weight;
    }

    public override string GetDescription()
    {
        return "Основна страва: " + base.GetDescription() + $", порція {Weight} г";
    }
}
