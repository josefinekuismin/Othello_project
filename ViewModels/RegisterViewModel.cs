using System.ComponentModel.DataAnnotations;

namespace Othello.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Användarnamn måste anges")]
        public string Username { get; set; }


        [Required(ErrorMessage = "Lösenord måste anges")]
        public string Password { get; set; }


        [Required(ErrorMessage = "Lösenord måste anges igen")]
        public string ConfirmPassword { get; set; }


        [Required(ErrorMessage = "Email måste anges")]
        public string Email { get; set; } 

    }
}
