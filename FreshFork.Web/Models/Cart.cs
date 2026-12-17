namespace FreshFork.Web.Models;

public class CartItem
{
    public int FoodItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string ImageUrl { get; set; } = "/images/foods/fallback.svg";
    public bool IsVeg { get; set; }
    public bool IsAvailable { get; set; } = true;

    public decimal LineTotal => UnitPrice * Quantity;
}

public class Cart
{
    public const string SessionKey = "FreshForkCart";

    // Business rules
    public const decimal TaxRate = 0.05m;              // 5% GST
    public const decimal FlatDeliveryCharge = 40m;
    public const decimal FreeDeliveryThreshold = 499m;

    public List<CartItem> Items { get; set; } = new();

    public int Count => Items.Sum(i => i.Quantity);
    public decimal Subtotal => Items.Sum(i => i.LineTotal);
    public decimal TaxAmount => Math.Round(Subtotal * TaxRate, 2);
    public decimal DeliveryCharge =>
        Subtotal == 0 ? 0 : (Subtotal >= FreeDeliveryThreshold ? 0 : FlatDeliveryCharge);
    public decimal Total => Subtotal + TaxAmount + DeliveryCharge;

    public void AddOrUpdate(FoodItem food, int quantity = 1)
    {
        var existing = Items.FirstOrDefault(i => i.FoodItemId == food.Id);
        if (existing is null)
        {
            Items.Add(new CartItem
            {
                FoodItemId = food.Id,
                Name = food.Name,
                UnitPrice = food.Price,
                Quantity = quantity,
                ImageUrl = food.ImagePath,
                IsVeg = food.IsVeg,
                IsAvailable = food.IsAvailable
            });
        }
        else
        {
            existing.Quantity += quantity;
            existing.UnitPrice = food.Price;
            existing.IsAvailable = food.IsAvailable;
        }
    }

    public void SetQuantity(int foodItemId, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.FoodItemId == foodItemId);
        if (item is null) return;
        if (quantity <= 0) Items.Remove(item);
        else item.Quantity = quantity;
    }

    public void Remove(int foodItemId) => Items.RemoveAll(i => i.FoodItemId == foodItemId);
    public void Clear() => Items.Clear();
}