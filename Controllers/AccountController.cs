using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Othello.Models;
using Othello.ViewModels;
using Othello_project.Data;

namespace Othello.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<UserModel> _passwordHasher = new PasswordHasher<UserModel>();


        public AccountController(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View("Login");
            }

            var user = await _context.User.FirstOrDefaultAsync(u => u.Username == loginViewModel.Username);

            if (user == null)
            {
                ViewBag.error = "Användare hittades inte";
                return View("Login", loginViewModel);
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginViewModel.Password);

            if (result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);


                return RedirectToAction("Index", "Home", new { area = "" });
            }
            ViewBag.error = "Felaktigt lösenord";
            return View("Login", loginViewModel);
        }

        public IActionResult Register()
        {
            return View("Register");
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel inputRegisterViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", inputRegisterViewModel);
            }
            // Kontrollerar om användarnamnet är ledigt
            var existingUser = await _context.User.FirstOrDefaultAsync(u => u.Username ==  inputRegisterViewModel.Username);
            if (existingUser != null)
            {
                ViewBag.error = "Användarnamet är upptaget!";
                return View("Register", inputRegisterViewModel);
            }
            // Skapar nytt konto
            if (inputRegisterViewModel.Password == inputRegisterViewModel.ConfirmPassword)
            {
                UserModel newUser = new UserModel
                {
                    Username = inputRegisterViewModel.Username,
                    Email = inputRegisterViewModel.Email,
                };
                newUser.PasswordHash = _passwordHasher.HashPassword(newUser, inputRegisterViewModel.Password);
                _context.User.Add(newUser);
                await _context.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserId", newUser.Id);
                HttpContext.Session.SetString("Username", newUser.Username);

                return RedirectToAction("Index", "Home");
            }
            ViewBag.error = "Lösenorden stämmer inte överens";
            return View("Register",inputRegisterViewModel);
        }

        public IActionResult Logout()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return View("Index");
            }

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

    }


}
