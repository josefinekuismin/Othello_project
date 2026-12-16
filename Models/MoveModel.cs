namespace Othello.Models;

public class MoveModel
{
    public int Id  { get; set; }
    
    public int GamePlayerId {get; set;}
    public GamePlayerModel GamePlayer {get; set;}

    public int Row { get; set; }
    
    public int Col {get;set;} 

    public DateTime Timestamp {get;set;}


}
