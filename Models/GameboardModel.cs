namespace Othello.Models;

public class GameboardModel
{
    public int Id  { get; set; }
    
    public int GameId {get; set;}

    public string? BoardState { get; set; }

    public GameModel Game {get; set;}

}
