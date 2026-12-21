using Microsoft.EntityFrameworkCore;
using Othello.Models;
using Othello_project.Data;

namespace Othello.Services
{
    public class GameService
    {
        private readonly ApplicationDbContext _context;

        public GameService(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }

        public async Task<int[,]> CreateBoard(int gameId)
        {
            // Initiera
            int[,] board = new int[8, 8];

            board[3, 3] = (int)PlayerColor.Black;
            board[3, 4] = (int)PlayerColor.White;
            board[4, 3] = (int)PlayerColor.White;
            board[4, 4] = (int)PlayerColor.Black;

            var gameBoard = new GameboardModel
            {
                BoardState = GameboardToString(board),
                GameId = gameId,
            };

            await _context.Gameboard.AddAsync(gameBoard);
            await _context.SaveChangesAsync();

            return board;
        }

        public string GameboardToString(int[,] boardArray)
        {
            string boardString = "";
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    boardString += boardArray[row, col];
                }
            }
            return boardString;
        }

        public int[,] GameboardToArray(string boardString)
        {
            int[,] boardArray = new int[8, 8];
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    boardArray[row, col] = boardString[row + col];
                }
            }
            return boardArray;
        }

        public async Task<int[,]> GetGameboard(int gameID)
        {
            GameboardModel board = await _context.Gameboard.FirstOrDefaultAsync(g => g.GameId == gameID);
            string boardString = board.BoardState;
            return GameboardToArray(boardString);
        }

        public async Task UpdateGameboard(GamePlayerModel player, int row, int col)
        {
            int[,] gameboard = await GetGameboard(player.GameId);
            gameboard[row, col] = (int)player.Color;


           // await _context.Gameboard.
            // await MakeMove(player,row,col);
       }

        public int[,] CalculateLegalMoves(GameboardModel gameboard, GamePlayerModel player)
        {
            int[,] gameboardArray = GameboardToArray(gameboard.BoardState);
            int[,] legalMoves = new int[8, 8];
            for (int row = 0; row < 8; row++) {
                for (int col = 0; col < 8; col++)
                {
                    if (gameboardArray[row, col] == 0)
                    {
                        bool nn = adjacentSupport(player, 1, 0, row, col, gameboardArray);
                        bool nw = adjacentSupport(player, 1, -1, row, col, gameboardArray);
                        bool ne = adjacentSupport(player, 1, 1, row, col, gameboardArray);

                        bool ss = adjacentSupport(player, -1, 0, row, col, gameboardArray);
                        bool sw = adjacentSupport(player, -1, -1, row, col, gameboardArray);
                        bool se = adjacentSupport(player, -1, 1, row, col, gameboardArray);

                        bool ww = adjacentSupport(player, 0, -1, row, col, gameboardArray);
                        bool ee = adjacentSupport(player, 0, 1, row, col, gameboardArray);

                        if (nn || nw || ne|| ss || sw || se || ww || ee)
                        {
                            legalMoves[row, col] = (int)player.Color;
                        }
                    }
                }
            }
            return legalMoves;
        }

        public bool adjacentSupport(GamePlayerModel player, int deltaRow, int deltaCol, int row, int col, int[,] boardArray)
        {
            int other;
            if (player.Color == PlayerColor.Black) {
                other = (int)PlayerColor.White;
            }
            else if (player.Color == PlayerColor.White) {

                other = (int)PlayerColor.Black;
            }
            else {
                return false;
            }

            // Kollar om draget är på spelplanen
            if (row + deltaRow < 0 || row + deltaRow > 7)
            {
                return false;
            }
            if (col + deltaCol < 0 || col + deltaCol > 7)
            {
                return false;
            }

            // Kollar om en motsatt bricka finns
            if (boardArray[row + deltaRow, col + deltaCol] != other)
            {
                return false;
            }

            // Kollar om utrymme finns för att lägga brickan på spelplanen
            if (row + deltaRow + deltaRow < 0 || row + deltaRow + deltaRow > 7)
            {
                return false;
            }
            if (col + deltaCol + deltaCol < 0 || col + deltaCol + deltaCol > 7)
            {
                return false;
            }

            return checkLineMatch(player.Color, deltaRow, deltaCol, row + deltaRow + deltaRow, col + deltaCol + deltaCol,boardArray);
        }

        public bool checkLineMatch(PlayerColor color, int deltaRow, int deltaCol, int row, int col, int[,] boardArray)
        {
            if (boardArray[row,col] == (int)color)
            {
                return true;
            }

            // Kollar om draget är på spelplanen
            if (row + deltaRow < 0 || row + deltaRow > 7)
            {
                return false;
            }
            if (col + deltaCol < 0 || col + deltaCol > 7)
            {
                return false;
            }
            return checkLineMatch(color,deltaRow,deltaCol,row+deltaRow,col+deltaCol,boardArray);
        }

        public async Task<MoveModel> MakeMove(GamePlayerModel player, int row, int col, int[,] boardArray)
        {
            MoveModel newMove = new MoveModel
            {
                GamePlayerId = player.Id,
                Row = row,
                Col = col,
                Timestamp = DateTime.UtcNow
            };

            await _context.Move.Add(newMove);
            await _context.SaveChangesAsync();
            return newMove;
        }

        public async Task<MoveModel?> GetMove(int gamePlayerId)
        {
            return await _context.Move.FirstOrDefaultAsync(g => g.Id == gamePlayerId);

        }
       

        public void SaveMove(int row, int col) 
        {
            // Kod här
        }

       
    }
}
