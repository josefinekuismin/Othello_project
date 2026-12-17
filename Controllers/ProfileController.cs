using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Othello.Models;
using Othello.ViewModels;
using Othello_project.Data;

namespace Othello.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> MyProfile()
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

            var model = new ProfileViewModel
            {
                Username = user.Username,
                Email = user.Email,
                ProfilePicture = user.ProfilePicture
            };

            return View(model);
        }

        // Visar formuläret för redigering
        [HttpGet]
        public async Task<IActionResult> Edit()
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

            var model = new EditProfileViewModel
            {
                Username = user.Username,
                CurrentProfilePicture = user.ProfilePicture
            };

            return View("EditProfile", model);
        }

        // Sparar ändringar av användarprofilen
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            EditProfileViewModel model)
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

            model.CurrentProfilePicture = user.ProfilePicture;

            if (!ModelState.IsValid)
            {
                return View("EditProfile", model);
            }

            // Kontrollerar om användarnamnet är upptaget
            var existingUser = await _context.User.AnyAsync(u =>
                u.Username == model.Username &&
                u.Id != userId.Value);

            if (existingUser)
            {
                ModelState.AddModelError(
                    "Username",
                    "Användarnamnet är redan upptaget.");

                return View("EditProfile", model);
            }

            // Filuppladdning implementeras senare
            if (model.ProfilePicture != null)
            {
                ModelState.AddModelError(
                    "ProfilePicture",
                    "Filuppladdning är ännu inte tillgänglig.");

                return View("EditProfile", model);
            }

            // Uppdaterar användarnamnet
            user.Username = model.Username;

            await _context.SaveChangesAsync();

            // Uppdaterar användarnamnet i sessionen
            HttpContext.Session.SetString(
                "Username", user.Username);

            TempData["SuccessMessage"] = "Din profil har uppdaterats!";

            return RedirectToAction("MyProfile");
        }
    }
}