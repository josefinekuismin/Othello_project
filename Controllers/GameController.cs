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
        public async Task<IActionResult> StartGame(int gameId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var game = await _context.Game.FindAsync(gameId);

            if (game == null)
            {
                return NotFound();
            }

            // Kontrollerar att användaren tillhör matchen
            var isPlayer = await _context.GamePlayer
                .AnyAsync(gp =>
                    gp.GameId == gameId &&
                    gp.UserId == userId.Value);

            if (!isPlayer)
            {
                return StatusCode(403);
            }

            // Om matchen fortfarande väntar på en motståndare
            if (game.Status == GameStatus.Waiting)
            {
                return RedirectToAction("Waiting", new { id = gameId });
            }

            // Hämtar det befintliga spelbrädet
            var gameboard = await _context.Gameboard
                .FirstOrDefaultAsync(b => b.GameId == gameId);

            if (gameboard == null || gameboard.BoardState == null)
            {
                return NotFound();
            }       

            HttpContext.Session.SetInt32("GameId", gameId);

            return View(gameboard);
        }

        [HttpPost]
        public IActionResult Game(int row, int col)
        {
            int gameId = (int)HttpContext.Session.GetInt32("GameId");
            int userId = (int)HttpContext.Session.GetInt32("UserId");

            GameModel game = _context.Game.Find(gameId);

            var players = game.GamePlayers.ToList();
            var currentPlayer = players.First(p => p.Color == game.CurrentColor);
            var nextPlayer = players.First(p => p.Color != game.CurrentColor);

            var userColor = _context.GamePlayer.Find(userId).Color;

            if (userColor == currentPlayer.Color)
            {
                return RedirectToAction("MakeMove");
            }
            else
            {
                return View("Waiting");
            }
        }

        [HttpGet]
        public IActionResult MakeMove()
        {
            return View("MakeMove");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MakeMove(
            int row, int col, int gameId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return Unauthorized();
            }

            try
            {
                await _gameService.PlayTurn(
                    gameId, userId.Value, row, col);

                return Json(new
                {
                    success = true
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    success = false,
                    message = "Unable to save the move. Please try again."
                });
            }
            catch (Npgsql.PostgresException ex)
                when (ex.SqlState == "40001")
            {
                return Conflict(new
                {
                    success = false,
                    message = "The game has changed. Please try again."
                });
            }
        }

        // Hämtar matchens aktuella tillstånd för AJAX
        [HttpGet]
        [ResponseCache(NoStore = true,
            Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> CheckGameStatus(int gameId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return Unauthorized();
            }

            // Hämtar matchen och spelbrädet
            var game = await _context.Game
                .AsNoTracking()
                .Include(g => g.GameBoard)
                .FirstOrDefaultAsync(g => g.Id == gameId);

            if (game == null)
            {
                return NotFound();
            }

            // Hämtar den inloggade spelarens information
            var gamePlayer = await _context.GamePlayer
                .AsNoTracking()
                .Include(gp => gp.User)
                .FirstOrDefaultAsync(gp =>
                    gp.GameId == gameId &&
                    gp.UserId == userId.Value);

            // Kontrollerar att användaren tillhör matchen
            if (gamePlayer == null)
            {
                return StatusCode(403);
            }

            // Hämtar motståndarens information
            var opponent = await _context.GamePlayer
                .AsNoTracking()
                .Include(gp => gp.User)
                .FirstOrDefaultAsync(gp =>
                    gp.GameId == gameId &&
                    gp.UserId != userId.Value);

            if (game.GameBoard == null)
            {
                return NotFound();
            }

            // Kontrollerar om det är användarens tur
            bool isMyTurn =
                game.Status == GameStatus.InProgress &&
                game.CurrentColor == gamePlayer.Color;

            // Returnerar matchens tillstånd som JSON
            return Json(new
            {
                gameId = game.Id,
                status = game.Status.ToString(),
                currentColor = game.CurrentColor.ToString(),
                myColor = gamePlayer.Color.ToString(),
                isMyTurn = isMyTurn,
                blackScore = game.BlackScore,
                whiteScore = game.WhiteScore,
                boardState = game.GameBoard.BoardState,

                // Den inloggade spelaren
                myUsername = gamePlayer.User.Username,
                myProfilePicture = gamePlayer.User.ProfilePicture,

                // Motståndaren
                opponentUsername = opponent?.User.Username,
                opponentProfilePicture = opponent?.User.ProfilePicture,
                opponentColor = opponent?.Color.ToString()
            });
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
                return RedirectToAction("StartGame", new { id });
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
        // Visar sidan för att ansluta till en match
        [HttpGet]
        public IActionResult Join()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(new JoinGameViewModel());
        }

        // Ansluter användaren till en befintlig match
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(JoinGameViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kontrollerar att användaren fortfarande finns
            var user = await _context.User.FindAsync(userId.Value);

            if (user == null)
            {
                HttpContext.Session.Clear();

                return RedirectToAction("Login", "Account");
            }

            // Kontrollerar formuläret
            if (!ModelState.IsValid || model.GameId == null)
            {
                return View(model);
            }

            int gameId = model.GameId.Value;

            // Skyddar mot samtidiga anslutningar och avbrytningar
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            try
            {
                // Hämtar matchen
                var game = await _context.Game.FindAsync(gameId);

                if (game == null)
                {
                    ModelState.AddModelError(
                        "GameId",
                        "Game not found.");

                    return View(model);
                }

                // Kontrollerar matchens status
                if (game.Status != GameStatus.Waiting)
                {
                    ModelState.AddModelError(
                        "GameId",
                        "This game is no longer available.");

                    return View(model);
                }

                // Hämtar matchens befintliga spelare
                var gamePlayers = await _context.GamePlayer
                    .Where(gp => gp.GameId == gameId)
                    .ToListAsync();

                // Förhindrar att användaren spelar mot sig själv
                if (gamePlayers.Any(gp => gp.UserId == userId.Value))
                {
                    ModelState.AddModelError(
                        "GameId",
                        "You cannot join your own game.");

                    return View(model);
                }

                // Kontrollerar att exakt en spelare väntar
                if (gamePlayers.Count != 1)
                {
                    ModelState.AddModelError(
                        "GameId",
                        "This game is not available.");

                    return View(model);
                }

                // Hämtar den första spelaren
                var firstPlayer = gamePlayers[0];

                // Tilldelar den andra spelaren motsatt färg
                var secondPlayer = new GamePlayerModel
                {
                    GameId = gameId,
                    UserId = userId.Value,

                    Color = firstPlayer.Color == PlayerColor.Black
                        ? PlayerColor.White
                        : PlayerColor.Black
                };

                // Lägger till spelaren i matchen
                _context.GamePlayer.Add(secondPlayer);

                // Startar matchen
                game.Status = GameStatus.InProgress;

                // Svart börjar alltid
                game.CurrentColor = PlayerColor.Black;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to join the game. Please try again.");

                return View(model);
            }
            catch (Npgsql.PostgresException ex)
                when (ex.SqlState == "40001")
            {
                ModelState.AddModelError(
                    string.Empty,
                    "The game has changed. Please try again.");

                return View(model);
            }

            // Sparar matchens ID i sessionen
            HttpContext.Session.SetInt32("GameId", gameId);

            // Skickar användaren till spelvyn
            return RedirectToAction("StartGame", new { gameId });
        }
    }
}

