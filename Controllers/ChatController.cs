using FlowerStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace FlowerStore.Controllers;

public class ChatController : Controller
{
    public IActionResult Index()
    {
        var history = ChatStore.GetHistory();
        return View(history);
    }
}
