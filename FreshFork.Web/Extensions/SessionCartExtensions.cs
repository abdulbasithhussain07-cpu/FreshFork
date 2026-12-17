using FreshFork.Web.Models;

namespace FreshFork.Web.Extensions;

public static class SessionCartExtensions
{
    public static Cart GetCart(this ISession session)
    {
        var json = session.GetString(Cart.SessionKey);
        if (string.IsNullOrEmpty(json))
            return new Cart();
        return System.Text.Json.JsonSerializer.Deserialize<Cart>(json) ?? new Cart();
    }

    public static void SetCart(this ISession session, Cart cart)
    {
        session.SetString(Cart.SessionKey, System.Text.Json.JsonSerializer.Serialize(cart));
    }
}