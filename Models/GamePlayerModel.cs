namespace Othello.Models;

public class GamePlayerModel
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public UserModel User { get; set; }

    public int GameId { get; set; }

    public GameModel Game {get; set;}

    public PlayerColor Color { get; set; }

    // Navigation property
      public ICollection<MoveModel> Moves { get; set; }
        = new List<MoveModel>();

    
}