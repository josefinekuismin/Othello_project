namespace Othello.Models;

public class UserModel
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    // Ska fungera med filuppladdning senare
    public string? ProfilePicture { get; set; }

    public string Email { get; set; } = string.Empty;

    // Navigation property
    public ICollection<GamePlayerModel> GamePlayers { get; set; }
        = new List<GamePlayerModel>();
}