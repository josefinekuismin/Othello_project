using Microsoft.EntityFrameworkCore;
using Othello.Models;
using Othello_project.Data;

namespace Othello.Services
{
    public class GameService
    {
        private string gameboard;
        private readonly ApplicationDbContext _context;

        public GameService(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }

        public async Task<int[,]> CreateBoard(int gameId)
        {
            // Initiera
            int[,] board = new int[8,8];

            board[3,3] = ((int)PlayerColor.Black);
            board[3,4] = ((int)PlayerColor.White);
            board[4,3] = ((int)PlayerColor.White);
            board[4,4] = ((int)PlayerColor.Black);

            // Gör om till sträng
            string boardString = "";
            for(int row = 0; row < 8; row++)
            {
                for(int col = 0; col < 8; col++)
                {
                    boardString += board[row,col];
                }
            }

            //Ladda upp till databasen
            var gameBoard = new GameboardModel
            {
                BoardState = boardString,
                GameId = gameId,
            };

            _context.Gameboard.Add(gameBoard);
            await _context.SaveChangesAsync();

            return board;
        }


        public bool IsMoveValid()
        {
            return false;
        }

        //public void UpdateGameboard(int gameID, int row, int col)  { }

        public async Task<GameboardModel?> GetGameboard(int gameID)
        {
            return await _context.Gameboard.FirstOrDefaultAsync(g => g.GameId == gameID);
            
        }

       


    }
}
