using RestaurantApp.Models;

namespace RestaurantApp.Services;

public static class GenericHelpers
{
    // Вибирає один з двох об'єктів за полем, яке повертає selector (більше значення перемагає)
    public static T ChooseBy<T, TKey>(T first, T second, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (selector(first).CompareTo(selector(second)) >= 0)
            return first;
        return second;
    }

    // Опис будь-якої страви: T обмежено базовим класом Dish, тому доступні Name, Category, Price
    public static string DescribeDish<T>(T dish) where T : Dish
    {
        return $"[{typeof(T).Name}] {dish.Name}, {dish.Category}, {dish.Price} грн";
    }

    // Оформлення замовлення з результатом OperationResult<Order>
    public static OperationResult<Order> PlaceOrder(Order order)
    {
        if (order.Items.Count == 0)
            return OperationResult<Order>.Failure($"Замовлення №{order.Number} порожнє");
        return OperationResult<Order>.Success(order, $"Замовлення №{order.Number} прийнято");
    }

    // Приготування страви з результатом OperationResult<Dish>
    public static OperationResult<Dish> Cook(Dish dish)
    {
        if (!dish.IsAvailable)
            return OperationResult<Dish>.Failure($"{dish.Name}: немає в наявності");
        return OperationResult<Dish>.Success(dish, $"{dish.Name}: готово");
    }
}
