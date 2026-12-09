using System.ComponentModel.DataAnnotations;

namespace Othello_project.Models
{
    public class PlayerDetails
    {

        [Key]
        public int id { get; set; }

        public string? username { get; set; }

        public string? password_hash { get; set; }

        public string? email { get; set; }
    }
    

}