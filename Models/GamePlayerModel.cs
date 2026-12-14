namespace Othello.Models;

public class GamePlayerModel
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameId { get; set; }

    public PlayerColor Color { get; set; }
}