using Npgsql;
using System.Data;
using Othello_project.Models;

namespace Othello_project.Models
{
    public class PlayerMethods
    {
        private readonly string _connectionString;

        public PlayerMethods(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public int InsertPlayer(PlayerDetails playerDetails, out string errormsg)
        {
        using NpgsqlConnection connection = new NpgsqlConnection(_connectionString);

        // Sql injektionsskydd med $1 osv...
        string npgSqlString = @"INSERT INTO Players (""username"", ""password_hash"", ""email"") VALUES ($1, $2, $3) RETURNING ""User_Id"";";
        using NpgsqlCommand command = new NpgsqlCommand(npgSqlString, connection);
        // För injektioner i sql-strängen ovan
        command.Parameters.AddWithValue(playerDetails.username);
        command.Parameters.AddWithValue(playerDetails.password_hash);
        command.Parameters.AddWithValue(playerDetails.email);

        try
        {
            connection.Open();
            int i = 0;
            i = command.ExecuteNonQuery();
            if (i == 1){
                errormsg = ""; }
            else {
                errormsg = "Insert command failed";}
            return i;
        }
        catch (Exception e)
        {
            errormsg = e.Message;
            return 0;
        }
        finally 
        { 
            connection.Close();
        }

    }
        }
}