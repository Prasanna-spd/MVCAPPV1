using System.ComponentModel.DataAnnotations;

namespace MVCAPPV1.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; } = null!; // added props
        public string Password { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
