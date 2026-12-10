using AmbaSoap.Models;
using AmbaSoap.Services;
using Microsoft.AspNetCore.Mvc;

namespace AmbaSoap.Controllers;

public class ContactController : Controller
{
    private readonly IMessageStore _messages;

    public ContactController(IMessageStore messages) => _messages = messages;

    [HttpGet]
    public IActionResult Index() => View(new ContactMessage());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Index(ContactMessage model)
    {
        if (!ModelState.IsValid) return View(model);

        model.ReceivedOn = DateTime.Now;
        _messages.Add(model);
        TempData["Toast"] = "Thank you! Your message has been received. We will get back to you soon.";
        return RedirectToAction(nameof(Index));
    }
}
