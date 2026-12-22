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

        public async Task<List<GamePlayerModel>> GetPlayers(int gameId)
        {
            List<GamePlayerModel> players = await _context.GamePlayer.Where(p => p.GameId == gameId).ToListAsync();
            return players;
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
                    boardArray[row, col] = int.Parse(boardString[row * 8 + col].ToString());
                }
            }
            return boardArray;
        }

        public async Task<GameboardModel> GetGameboardModel(int boardId)
        {
            return await _context.Gameboard.FindAsync(boardId);
           
        }
        
        public async Task UpdateBoard(int boardId,GamePlayerModel player, int row, int col)
        {
            GameboardModel oldBoard = await GetGameboardModel(boardId);
            int[,] tempArray = GameboardToArray(oldBoard.BoardState);
            tempArray[row, col] = (int)player.Color;
            GameboardModel newBoard = new GameboardModel
            {
                Id = boardId,
                GameId = player.GameId,
                BoardState = GameboardToString(tempArray)
            };

            //detach this entity from the database
            _context.Gameboard.Entry(oldBoard).State = EntityState.Detached;

            //set the state from the entity that you just received to modified 
            _context.Gameboard.Entry(newBoard).State = EntityState.Modified;
            _context.SaveChanges();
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

                        if (nn || nw || ne || ss || sw || se || ww || ee)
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

        public async Task MakeMove(GamePlayerModel player, int row, int col, GameboardModel board)
        {
            // Hämtar alla giltiga drag utifrån det nuvarande brädet
            int[,] legalMoves = CalculateLegalMoves(board, player);

            if (legalMoves[row,col] == (int)player.Color)
            {
                MoveModel newMove = new MoveModel
                {
                    Id = player.GameId,
                    GamePlayerId = player.Id,
                    Row = row,
                    Col = col,
                    Timestamp = DateTime.UtcNow
                };

                // Gör drag och uppdatera spelplanen
                _context.Move.Add(newMove);
                await _context.SaveChangesAsync();
                await UpdateBoard(board.Id, player, row, col);
            }
            else
            {
                throw new Exception("Draget är inte giltigt");
            }
        }

        public void PassTurn(GameModel game, GameboardModel board)
        {
                      
            
        }

        public bool hasWinner(GamePlayerModel playerBlack, GamePlayerModel playerWhite, GameboardModel board)
        {
            bool fullBoard = true;
            // Kollar om spelplanen är full
            int[,] boardArray = GameboardToArray(board.BoardState);
            foreach (int x in boardArray)
            {
                if(x == 0)
                {
                    fullBoard = false;
                    break;
                }
            }

            if(fullBoard)
            {
                return true;
            }

            // kollar om möjliga drag finns kvar för minst en spelare
            bool blackCanMove = false;
            bool whiteCanMove = false;

            int[,] availableMovesBlack = CalculateLegalMoves(board, playerBlack);
            int[,] availableMovesWhite = CalculateLegalMoves(board, playerWhite);

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    if (availableMovesBlack[row,col] != 0)
                    {
                        blackCanMove = true;
                    }
                    if (availableMovesWhite[row, col] != 0)
                    {
                        whiteCanMove = true;
                    }

                }
            }
            return !blackCanMove && !whiteCanMove;
        }

        public int getPlayerScore(GamePlayerModel player)
        {
            if(player.Color == PlayerColor.Black)
            {
                return player.Game.BlackScore;
            }

            if (player.Color == PlayerColor.White)
            {
                return player.Game.WhiteScore;
            }
            else
            {
                return 0;
            }
        }
       
    }
}
