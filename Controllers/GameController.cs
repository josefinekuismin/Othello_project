using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Othello.Models;
using Othello.ViewModels;
using Othello_project.Data;
using Othello.Services;

namespace Othello.Controllers
{
    public class GameController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GameService _gameService;

        public GameController(
            ApplicationDbContext context,
            GameService gameService)
        {
            _context = context;
            _gameService = gameService;
        }

        // Skapar en ny match
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.User.FindAsync(userId.Value);

            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            // Startar en databastransaktion
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            // Skapar matchen
            var game = new GameModel
            {
                Status = GameStatus.Waiting,
                CurrentColor = PlayerColor.Black,
                BlackScore = 2,
                WhiteScore = 2
            };

            _context.Game.Add(game);

            await _context.SaveChangesAsync();

            // Hämtar det genererade Game-ID:t
            int gameId = game.Id;

            // Anropar Sveas metod för att skapa spelbrädet
            await _gameService.CreateBoard(gameId);

            // Kopplar den första spelaren till matchen
            var gamePlayer = new GamePlayerModel
            {
                GameId = gameId,
                UserId = userId.Value,

                Color = Random.Shared.Next(2) == 0
                    ? PlayerColor.Black
                    : PlayerColor.White
            };

            _context.GamePlayer.Add(gamePlayer);

            await _context.SaveChangesAsync();

            // Slutför transaktionen
            await transaction.CommitAsync();

            // Sparar matchens ID i sessionen
            HttpContext.Session.SetInt32("GameId", gameId);

            return RedirectToAction(
                "Waiting", new { id = gameId });
        }

        // Visar väntesidan
        [HttpGet]
        public async Task<IActionResult> Waiting(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.User.FindAsync(userId.Value);

            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            // Hämtar matchen
            var game = await _context.Game.FindAsync(id);

            if (game == null)
            {
                return NotFound();
            }

            // Kontrollerar att användaren tillhör matchen
            var gamePlayer = await _context.GamePlayer
                .FirstOrDefaultAsync(gp =>
                    gp.GameId == id &&
                    gp.UserId == userId.Value);

            if (gamePlayer == null)
            {
                return StatusCode(403);
            }

            var model = new WaitingGameViewModel
            {
                GameId = game.Id,
                Username = user.Username,
                ProfilePicture = user.ProfilePicture,
                Color = gamePlayer.Color,
                Status = game.Status
            };

            return View(model);
        }

        // Visar spelvyn
        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var game = await _context.Game.FindAsync(id);

            if (game == null)
            {
                return NotFound();
            }

            // Kontrollerar att användaren tillhör matchen
            var isPlayer = await _context.GamePlayer
                .AnyAsync(gp =>
                    gp.GameId == id &&
                    gp.UserId == userId.Value);

            if (!isPlayer)
            {
                return StatusCode(403);
            }

            // Om matchen fortfarande väntar på en motståndare
            if (game.Status == GameStatus.Waiting)
            {
                return RedirectToAction("Waiting", new { id });
            }

            // Hämtar det befintliga spelbrädet
            var gameboard = await _gameService.GetGameboard(id);

            if (gameboard == null)
            {
                return NotFound();
            }

            HttpContext.Session.SetInt32("GameId", id);

            return View(gameboard);
        }
        // Avbryter en väntande match
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Startar en databastransaktion
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            // Hämtar matchen
            var game = await _context.Game.FindAsync(id);

            if (game == null)
            {
                return NotFound();
            }

            // Kontrollerar att matchen inte har börjat
            if (game.Status != GameStatus.Waiting)
            {
                return RedirectToAction("Index", new { id });
            }

            // Hämtar matchens spelare
            var gamePlayers = await _context.GamePlayer
                .Where(gp => gp.GameId == id)
                .ToListAsync();

            // Kontrollerar att användaren äger den väntande matchen
            if (gamePlayers.Count != 1 ||
                gamePlayers[0].UserId != userId.Value)
            {
                return StatusCode(403);
            }

            // Hämtar spelbrädet
            var gameboard = await _context.Gameboard
                .FirstOrDefaultAsync(gb => gb.GameId == id);

            // Raderar spelbrädet
            if (gameboard != null)
            {
                _context.Gameboard.Remove(gameboard);
            }

            // Raderar spelaren från matchen
            _context.GamePlayer.RemoveRange(gamePlayers);

            // Raderar matchen
            _context.Game.Remove(game);

            // Sparar ändringarna
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            // Tar bort matchens ID från sessionen
            if (HttpContext.Session.GetInt32("GameId") == id)
            {
                HttpContext.Session.Remove("GameId");
            }

            TempData["SuccessMessage"] = "Game cancelled.";

            return RedirectToAction("Index", "Home");
        }
    }
}

