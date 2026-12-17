using Microsoft.AspNetCore.Mvc;

namespace Othello.Controllers
{
    public class GameController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
