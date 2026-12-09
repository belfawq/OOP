using RestaurantApp.Models;

namespace RestaurantApp.Services;

public static class MenuAnalyzer
{
    // Pattern matching за типом і властивостями страви
    public static string Classify(Dish dish)
    {
        return dish switch
        {
            { IsAvailable: false } => "немає в наявності",
            MainDish { Weight: >= 300 } => "ситна основна страва",
            MainDish => "основна страва",
            Dessert { Calories: > 400 } => "калорійний десерт",
            Dessert => "легкий десерт",
            Drink => "напій",
            _ => "інша страва"
        };
    }

    // Relational patterns для цінової категорії
    public static string PriceLevel(Money price)
    {
        return price.Amount switch
        {
            < 100 => "бюджетна",
            <= 200 => "середня",
            _ => "преміум"
        };
    }

    // Безпечна робота з null: якщо примітки немає або вона порожня
    public static string NoteText(string? note)
    {
        if (string.IsNullOrWhiteSpace(note))
            return "без приміток";
        return note;
    }

    // Діапазони: код "ORD-0007" -> префікс "ORD" і номер "0007"
    public static string DescribeCode(string code)
    {
        if (code.Length < 5 || code[3] != '-')
            return $"Код '{code}' некоректний";

        string prefix = code[..3];     // перші 3 символи
        string number = code[4..];     // усе після дефіса
        char last = code[^1];          // останній символ
        return $"Префікс: {prefix}, номер: {number}, остання цифра: {last}";
    }
}
