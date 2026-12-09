namespace RestaurantApp.Models;

// Незмінне зведення про страву (record). Note - необов'язкова примітка, тому string?
public record MenuItemSnapshot(string Name, string Category, Money Price, bool IsAvailable, string? Note);
