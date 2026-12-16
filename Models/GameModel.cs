namespace Othello.Models;

public class GameModel
{
    public int Id { get; set; }

    public GameStatus Status { get; set; } = GameStatus.Waiting;

    // Svart börjar alltid enligt Othellos regler
    public PlayerColor CurrentColor { get; set; } = PlayerColor.Black;

    public int BlackScore { get; set; }

    public int WhiteScore { get; set; }

    // Navigation property
    public ICollection<GamePlayerModel> GamePlayers { get; set; }
        = new List<GamePlayerModel>();

    public GameboardModel GameBoard {get; set;}

    //test
}
