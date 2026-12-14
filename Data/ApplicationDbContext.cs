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

    public DbSet<MoveModel> Move { get; set; }
    public DbSet<GameboardModel> Gameboard { get; set; } 
}