using Othello_project.Models;
using Microsoft.AspNetCore.Mvc;

namespace Othello_project.Controllers
{
    public class PlayerController : Controller
    {
        private readonly PlayerMethods _userMethods;
        
        public PlayerController(PlayerMethods userMethods)
        {
            _userMethods = userMethods;
        }

        public IActionResult InsertPlayer()
        {
            PlayerDetails playerDetails = new PlayerDetails();
            int i  = 0;
            string error = "";

            playerDetails.username = "Sverkis05";
            playerDetails.password_hash = "1234";
            playerDetails.email = "Sverkismail";

            i = _userMethods.InsertPlayer(playerDetails, out error);
            ViewBag.error = error;
            ViewBag.antal = i;

            return View("InsertPlayer");
        }
    }
    }