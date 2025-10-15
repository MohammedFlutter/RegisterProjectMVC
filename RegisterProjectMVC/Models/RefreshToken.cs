using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace auth_test.Data.Models
{
    public class RefreshToken
    {
        [Key]
        public required string Token { get; set; }
        [Required]
        public required string UserId { get; set; }

        public DateTime ExpiredDate { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsRevoke { get; set; }

        [NotMapped]
        public bool IsValid => DateTime.UtcNow < ExpiredDate && !IsRevoke;

    }
}
