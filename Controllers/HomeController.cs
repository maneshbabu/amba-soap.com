using System.Diagnostics;
using AmbaSoap.Models;
using AmbaSoap.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmbaSoap.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _products;

    public HomeController(IProductService products) => _products = products;

    public IActionResult Index() => View(_products.GetAll());

    public IActionResult About() => View();

    public IActionResult Ingredients() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
