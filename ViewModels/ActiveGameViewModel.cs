using Othello.Models;

namespace Othello.ViewModels
{
    public class ActiveGameViewModel
    {
        public string BoardState { get; set; }
        public List<GamePlayerModel> Players { get; set; }

    }
}
