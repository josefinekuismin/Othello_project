using System.ComponentModel.DataAnnotations;

namespace Othello.ViewModels;

public class JoinGameViewModel
{
    [Required(ErrorMessage = "Please enter a Game ID.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Please enter a valid Game ID.")]
    public int? GameId { get; set; }
}