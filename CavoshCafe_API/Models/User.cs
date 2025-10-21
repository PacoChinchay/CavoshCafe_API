using System.ComponentModel.DataAnnotations;

namespace CavoshCafe_API.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string Role { get; set; } = "Customer";

        public ICollection<Address> Addresses { get; set; }
    }
}
