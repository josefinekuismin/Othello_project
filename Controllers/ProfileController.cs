using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Othello.Models;
using Othello.ViewModels;
using Othello_project.Data;
using Othello.Services;

namespace Othello.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly StorageService _storageService;

        public ProfileController(
            ApplicationDbContext context,
            StorageService storageService)
        {
            _context = context;
            _storageService = storageService;
        }

        // Visar användarens profil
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
            // Sparar adressen till den gamla profilbilden
            var oldProfilePicture = user.ProfilePicture;

            // Håller reda på om en ny bild har laddats upp
            string? newProfilePicture = null;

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

            // Kontrollerar om användaren valt en ny profilbild
            if (model.ProfilePicture != null)
            {
                var validationError =
                    await ValidateProfilePictureAsync(
                        model.ProfilePicture);

                if (validationError != null)
                {
                    ModelState.AddModelError(
                        "ProfilePicture",
                        validationError);

                    return View("EditProfile", model);
                }

                try
                {
                    // Laddar upp bilden till Supabase Storage
                    var imageUrl =
                        await _storageService.UploadProfilePictureAsync(
                            model.ProfilePicture);

                    // Sparar bildens URL på användaren
                    user.ProfilePicture = imageUrl;
                    user.ProfilePicture = imageUrl;
                    newProfilePicture = imageUrl;
                }
                catch (HttpRequestException)
                {
                    ModelState.AddModelError(
                        "ProfilePicture",
                        "Bilden kunde inte laddas upp. Försök igen.");

                    return View("EditProfile", model);
                }
            }

            // Uppdaterar användarnamnet
            user.Username = model.Username;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Försöker radera den nya bilden om databassparningen misslyckas
                if (newProfilePicture != null)
                {
                    try
                    {
                        await _storageService.DeleteProfilePictureAsync(
                            newProfilePicture);
                    }
                    catch (HttpRequestException)
                    {
                        Console.WriteLine(
                            "Den nya profilbilden kunde inte raderas.");
                    }
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Profilen kunde inte sparas. Försök igen.");

                return View("EditProfile", model);
            }

            // Raderar den gamla bilden efter lyckad databassparning
            if (newProfilePicture != null &&
                oldProfilePicture != newProfilePicture)
            {
                try
                {
                    await _storageService.DeleteProfilePictureAsync(
                        oldProfilePicture);
                }
                catch (HttpRequestException)
                {
                    Console.WriteLine(
                        "Den gamla profilbilden kunde inte raderas.");
                }
            }

            // Uppdaterar användarnamnet i sessionen
            HttpContext.Session.SetString(
                "Username", user.Username);

            TempData["SuccessMessage"] =
                "Din profil har uppdaterats!";

            return RedirectToAction("MyProfile");
        }

        // Visar bekräftelsesidan för borttagning av konto
        [HttpGet]
        public async Task<IActionResult> Delete()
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

            return View("DeleteProfile", model);
        }

        // Raderar användarens konto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed()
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

            // Sparar profilbildens URL innan användaren raderas
            var profilePicture = user.ProfilePicture;

            // Raderar användaren från databasen
            try
            {
                _context.User.Remove(user);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Kontot kunde inte raderas.");

                var model = new ProfileViewModel
                {
                    Username = user.Username,
                    Email = user.Email,
                    ProfilePicture = user.ProfilePicture
                };

                return View("DeleteProfile", model);
            }

            // Raderar profilbilden från Supabase Storage
            try
            {
                await _storageService.DeleteProfilePictureAsync(
                    profilePicture);
            }
            catch (HttpRequestException)
            {
                Console.WriteLine(
                    "Profilbilden kunde inte raderas från Storage.");
            }
            finally
            {
                // Loggar ut användaren
                HttpContext.Session.Clear();
            }

            TempData["SuccessMessage"] =
                "Ditt användarkonto har raderats.";

            return RedirectToAction("Login", "Account");
        }

        // Validerar profilbildens storlek, filtyp och filsignatur
        private async Task<string?> ValidateProfilePictureAsync(
            IFormFile file)
        {
            // Maximal filstorlek: 5 MB
            const long maxFileSize = 5 * 1024 * 1024;

            // Kontrollerar att filen inte är tom
            if (file.Length == 0)
            {
                return "Filen är tom.";
            }

            // Kontrollerar filstorleken
            if (file.Length > maxFileSize)
            {
                return "Bilden får vara max 5 MB.";
            }

            // Hämtar filens ändelse
            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            // Kontrollerar tillåtna filändelser
            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                return "Endast JPG- och PNG-bilder är tillåtna.";
            }

            // Läser filens första åtta bytes
            using var stream = file.OpenReadStream();

            var header = new byte[8];

            int bytesRead = await stream.ReadAtLeastAsync(
                header,
                header.Length,
                false);

            // Kontrollerar PNG-signaturen
            bool isPng = bytesRead >= 8 &&
                header.SequenceEqual(new byte[]
                {
                    137, 80, 78, 71, 13, 10, 26, 10
                });

            // Kontrollerar JPEG-signaturen
            bool isJpeg = bytesRead >= 3 &&
                header[0] == 255 &&
                header[1] == 216 &&
                header[2] == 255;

            // Godkänner PNG-bilder
            if (isPng &&
                extension == ".png" &&
                file.ContentType == "image/png")
            {
                return null;
            }

            // Godkänner JPEG-bilder
            if (isJpeg &&
                (extension == ".jpg" || extension == ".jpeg") &&
                file.ContentType == "image/jpeg")
            {
                return null;
            }

            return "Filen är inte en tillåten bild.";
        }
    }
}