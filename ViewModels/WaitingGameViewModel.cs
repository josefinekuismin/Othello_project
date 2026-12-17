using Othello.Models;

namespace Othello.ViewModels;

public class WaitingGameViewModel
{
    public int GameId { get; set; }

    public string Username { get; set; } = string.Empty;

    public string? ProfilePicture { get; set; }

    public PlayerColor Color { get; set; }

    public GameStatus Status { get; set; }
}