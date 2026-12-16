using System.ComponentModel.DataAnnotations;

namespace Othello.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Användarnamn måste anges")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Lösenord måste anges")]
        public string Password { get; set; }
    }
}
