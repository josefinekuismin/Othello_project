namespace Othello.Models;

public enum GameStatus
{
    // Väntar på spelare 
    Waiting,
    // Matchen är pågående
    InProgress,
    // Matchen är avslutad
    Finished
}