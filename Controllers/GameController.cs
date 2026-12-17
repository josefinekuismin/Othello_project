using Microsoft.AspNetCore.Mvc;
using Othello.Services;
using Othello_project.Data;

namespace Othello.Controllers
{
    public class GameController : Controller
    {       
            private readonly GameService _gameService;

            public GameController(GameService gameService)
            {
                _gameService = gameService;
            }

            public IActionResult Index()
            {
                if (HttpContext.Session.GetInt32("UserId") == null)
                {
                    return RedirectToAction("Index", "Account", new { area = "" });
                }

                _gameService.CreateBoard(HttpContext.Session.GetInt32("GameId"));

                return View();
            }
    }
}
