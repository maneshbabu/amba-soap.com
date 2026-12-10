using AmbaSoap.Models;
using AmbaSoap.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmbaSoap.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cart;
    private readonly IOrderStore _orders;

    public CartController(ICartService cart, IOrderStore orders)
    {
        _cart = cart;
        _orders = orders;
    }

    public IActionResult Index()
    {
        var subtotal = _cart.Subtotal;
        ViewData["Subtotal"] = subtotal;
        ViewData["Shipping"] = _cart.ShippingFor(subtotal);
        return View(_cart.GetItems());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Add(int id, int quantity = 1, string? returnUrl = null)
    {
        _cart.Add(id, quantity);
        TempData["Toast"] = "Added to your cart.";
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Update(int id, int quantity)
    {
        _cart.SetQuantity(id, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        _cart.Remove(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Checkout()
    {
        var items = _cart.GetItems();
        if (items.Count == 0) return RedirectToAction(nameof(Index));
        return View(BuildCheckout(new CheckoutViewModel()));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Checkout(CheckoutViewModel model)
    {
        var items = _cart.GetItems();
        if (items.Count == 0) return RedirectToAction(nameof(Index));

        if (!ModelState.IsValid)
            return View(BuildCheckout(model));

        var subtotal = items.Sum(i => i.LineTotal);
        var shipping = _cart.ShippingFor(subtotal);

        var order = _orders.Save(new Order
        {
            FullName = model.FullName,
            Phone = model.Phone,
            Email = model.Email,
            Address = model.Address,
            City = model.City,
            Pincode = model.Pincode,
            PaymentMethod = "Cash on Delivery",
            Items = items,
            Subtotal = subtotal,
            Shipping = shipping,
            Total = subtotal + shipping
        });

        _cart.Clear();
        return RedirectToAction(nameof(Confirmation), new { id = order.OrderNumber });
    }

    public IActionResult Confirmation(string id)
    {
        var order = _orders.Find(id);
        if (order is null) return RedirectToAction("Index", "Home");
        return View(order);
    }

    private CheckoutViewModel BuildCheckout(CheckoutViewModel model)
    {
        model.Items = _cart.GetItems();
        model.Subtotal = model.Items.Sum(i => i.LineTotal);
        model.Shipping = _cart.ShippingFor(model.Subtotal);
        model.Total = model.Subtotal + model.Shipping;
        return model;
    }
}
