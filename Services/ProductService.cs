using AmbaSoap.Models;

namespace AmbaSoap.Services;

public interface IProductService
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(int id);
    IReadOnlyList<Product> Search(string? query);
    IReadOnlyList<Product> GetRelated(int id, int count = 3);
}

/// <summary>
/// Product catalogue held in memory. Replace the list with a real data source later if needed;
/// controllers only depend on IProductService.
/// </summary>
public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product
        {
            Id = 1,
            Name = "Amba Ayurvedic Bath Soap",
            Variant = "Neem & Tulsi",
            Tagline = "Purifying daily cleanse",
            Description = "A clarifying bar made with neem and holy basil (tulsi) for a clean, fresh feeling. " +
                          "Gentle enough for everyday use, with a green herbal fragrance.",
            Price = 99m,
            SkinType = "Normal to oily",
            ColorFrom = "#8fb573", ColorTo = "#3f6b3a",
            KeyIngredients = new() { "Neem", "Tulsi", "Coconut oil", "Aloe vera" },
            Benefits = new() { "Deep yet gentle cleansing", "Fresh herbal fragrance", "Leaves skin feeling clean and balanced" }
        },
        new Product
        {
            Id = 2,
            Name = "Amba Ayurvedic Bath Soap",
            Variant = "Sandalwood & Turmeric",
            Tagline = "Radiance and calm",
            Description = "Warm sandalwood and golden turmeric in a creamy, moisturising bar. " +
                          "A traditional combination for a soft, glowing look.",
            Price = 129m,
            SkinType = "All skin types",
            ColorFrom = "#f0c96b", ColorTo = "#c48a2b",
            KeyIngredients = new() { "Sandalwood", "Turmeric", "Shea butter", "Sesame oil" },
            Benefits = new() { "Soft, smooth feel", "Naturally warm woody aroma", "Evens the look of skin tone" }
        },
        new Product
        {
            Id = 3,
            Name = "Amba Ayurvedic Bath Soap",
            Variant = "Aloe & Vetiver",
            Tagline = "Cooling and soothing",
            Description = "Cooling aloe vera and earthy vetiver (khus) for hot days. " +
                          "A light, refreshing lather that leaves skin comfortable.",
            Price = 119m,
            SkinType = "Dry to sensitive",
            ColorFrom = "#a9d4b5", ColorTo = "#4f8f6a",
            KeyIngredients = new() { "Aloe vera", "Vetiver (khus)", "Olive oil", "Cucumber extract" },
            Benefits = new() { "Cooling, refreshing feel", "Helps retain skin moisture", "Mild, soothing lather" }
        },
        new Product
        {
            Id = 4,
            Name = "Amba Ayurvedic Bath Soap",
            Variant = "Kumkumadi Rose",
            Tagline = "Festive glow ritual",
            Description = "Inspired by kumkumadi, a classic saffron-based blend, with rose petals for a luxurious, " +
                          "floral bathing experience.",
            Price = 169m,
            SkinType = "All skin types",
            ColorFrom = "#f2a7a0", ColorTo = "#b85a6a",
            KeyIngredients = new() { "Saffron", "Rose petals", "Almond oil", "Manjistha" },
            Benefits = new() { "Rich, creamy lather", "Gentle rose fragrance", "A pampering, gift-worthy bar" }
        }
    };

    public IReadOnlyList<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public IReadOnlyList<Product> Search(string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return _products;
        var q = query.Trim();
        return _products.Where(p =>
                p.Variant.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Tagline.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.SkinType.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.KeyIngredients.Any(i => i.Contains(q, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public IReadOnlyList<Product> GetRelated(int id, int count = 3) =>
        _products.Where(p => p.Id != id).Take(count).ToList();
}
