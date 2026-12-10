using AmbaSoap.Models;

namespace AmbaSoap.Services;

public interface ICartService
{
    List<CartItem> GetItems();
    int Count { get; }
    decimal Subtotal { get; }
    decimal ShippingFor(decimal subtotal);
    void Add(int productId, int quantity);
    void SetQuantity(int productId, int quantity);
    void Remove(int productId);
    void Clear();
}

/// <summary>Shopping cart stored in the visitor's session (server memory, no database).</summary>
public class CartService : ICartService
{
    private const string CartKey = "AMBA_CART";
    public const decimal FreeShippingAbove = 499m;
    public const decimal FlatShipping = 49m;

    private readonly IHttpContextAccessor _http;
    private readonly IProductService _products;

    public CartService(IHttpContextAccessor http, IProductService products)
    {
        _http = http;
        _products = products;
    }

    private ISession Session => _http.HttpContext!.Session;

    public List<CartItem> GetItems() => Session.GetJson<List<CartItem>>(CartKey) ?? new List<CartItem>();

    public int Count => GetItems().Sum(i => i.Quantity);

    public decimal Subtotal => GetItems().Sum(i => i.LineTotal);

    public decimal ShippingFor(decimal subtotal) =>
        subtotal == 0 || subtotal >= FreeShippingAbove ? 0m : FlatShipping;

    public void Add(int productId, int quantity)
    {
        var product = _products.GetById(productId);
        if (product is null || quantity < 1) return;

        var items = GetItems();
        var existing = items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null)
        {
            items.Add(new CartItem
            {
                ProductId = product.Id,
                Name = $"{product.Name} - {product.Variant}",
                UnitPrice = product.Price,
                Quantity = Math.Min(quantity, 20),
                ColorFrom = product.ColorFrom,
                ColorTo = product.ColorTo
            });
        }
        else
        {
            existing.Quantity = Math.Min(existing.Quantity + quantity, 20);
        }
        Session.SetJson(CartKey, items);
    }

    public void SetQuantity(int productId, int quantity)
    {
        var items = GetItems();
        var item = items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null) return;

        if (quantity < 1) items.Remove(item);
        else item.Quantity = Math.Min(quantity, 20);

        Session.SetJson(CartKey, items);
    }

    public void Remove(int productId)
    {
        var items = GetItems();
        items.RemoveAll(i => i.ProductId == productId);
        Session.SetJson(CartKey, items);
    }

    public void Clear() => Session.Remove(CartKey);
}
