namespace Othello.Models;

public class GameModel
{
    public int Id { get; set; }

    public GameStatus Status { get; set; } = GameStatus.Waiting;

    // Svart börjar alltid enligt Othellos regler
    public PlayerColor CurrentColor { get; set; } = PlayerColor.Black;

    public int BlackScore { get; set; }

    public int WhiteScore { get; set; }
}