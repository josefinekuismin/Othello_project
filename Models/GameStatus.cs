namespace Othello.Models;

public enum GameStatus
{
    // Väntar på spelare 
    Waiting,
    // Matchen är pågående
    InProgress,
    // MAtchen är avslutad
    Finished
}