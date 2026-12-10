namespace AmbaSoap.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Variant { get; set; } = "";
    public string Tagline { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string Weight { get; set; } = "100 g";
    public string SkinType { get; set; } = "";

    /// <summary>Colour used for the soap bar illustration (CSS colours).</summary>
    public string ColorFrom { get; set; } = "#7da36a";
    public string ColorTo { get; set; } = "#3f6b3a";

    public List<string> KeyIngredients { get; set; } = new();
    public List<string> Benefits { get; set; } = new();
    public string HowToUse { get; set; } =
        "Wet skin, lather the soap between wet hands or on a loofah, massage gently, rinse well.";
}
