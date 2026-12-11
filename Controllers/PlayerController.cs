using Othello_project.Models;
using Microsoft.AspNetCore.Mvc;

namespace Othello_project.Controllers
{
    public class PlayerController : Controller
    {
        private readonly PlayerMethods _playerMethods;
        
        public PlayerController(PlayerMethods playerMethods)
        {
            _playerMethods = playerMethods;
        }

        public IActionResult InsertPlayer()
        {
            PlayerDetails playerDetails = new PlayerDetails();
            int i  = 0;
            string error = "";

            playerDetails.username = "test2";
            playerDetails.password_hash = "12345";
            playerDetails.email = "test2@gmail.com";

            i = _playerMethods.InsertPlayer(playerDetails, out error);
            ViewBag.error = error;
            ViewBag.antal = i;

            return View("InsertPlayer");
        }
    }
    }