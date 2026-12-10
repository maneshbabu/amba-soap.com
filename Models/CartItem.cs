namespace AmbaSoap.Models;

public class CartItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string ColorFrom { get; set; } = "";
    public string ColorTo { get; set; } = "";

    public decimal LineTotal => UnitPrice * Quantity;
}
