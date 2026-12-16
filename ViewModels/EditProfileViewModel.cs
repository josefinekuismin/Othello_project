using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Othello.ViewModels;

public class EditProfileViewModel
{
    [Required(ErrorMessage = "Ange ett nytt användarnamn.")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    public IFormFile? ProfilePicture { get; set; }

    public string? CurrentProfilePicture { get; set; }
}