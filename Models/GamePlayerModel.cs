namespace Othello.Models;

public class GamePlayerModel
{
    public int Id { get; set; }

    public UserModel UserId { get; set; }

    public GameModel GameId { get; set; }

    public PlayerColor Color { get; set; }
}