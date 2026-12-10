using AmbaSoap.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmbaSoap.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _products;

    public ProductsController(IProductService products) => _products = products;

    public IActionResult Index(string? q)
    {
        ViewData["Query"] = q;
        return View(_products.Search(q));
    }

    public IActionResult Details(int id)
    {
        var product = _products.GetById(id);
        if (product is null) return NotFound();

        ViewData["Related"] = _products.GetRelated(id);
        return View(product);
    }
}
