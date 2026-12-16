using Microsoft.EntityFrameworkCore;
using Othello.Models;

namespace Othello_project.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Databastabeller
    public DbSet<MoveModel> Move { get; set; }
    public DbSet<GameboardModel> Gameboard { get; set; }
    public DbSet<GameModel> Game { get; set; } 
    public DbSet<UserModel> User { get; set; } 
    public DbSet<GamePlayerModel> GamePlayer { get; set; } 


}