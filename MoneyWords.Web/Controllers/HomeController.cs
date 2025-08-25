using Microsoft.AspNetCore.Mvc;
using MoneyWords.Core;
using MoneyWords.Web.Models;

namespace MoneyWords.Web.Controllers;

public class HomeController : Controller
{
    private readonly IAmountToWordsConverter _converter;

    public HomeController(IAmountToWordsConverter converter)
    {
        _converter = converter;
    }

    [HttpGet]
    public IActionResult Index() => View(new AmountViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(AmountViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        model.Result = _converter.Convert(model.Amount!.Value);
        return View(model);
    }
}
