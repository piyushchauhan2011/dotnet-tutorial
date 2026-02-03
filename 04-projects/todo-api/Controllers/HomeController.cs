using Microsoft.AspNetCore.Mvc;
using TodoApi.Services;

namespace TodoApi.Controllers;

public class HomeController : Controller
{
    private readonly ITodoService _todoService;

    public HomeController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    public IActionResult Index()
    {
        var todos = _todoService.GetAll();
        return View(todos);
    }
}
