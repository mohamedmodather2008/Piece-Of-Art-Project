using System.ComponentModel.DataAnnotations;

namespace Piece_Of_Art.models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

         
        public  ICollection<ArtPice>? ArtPieces { get; set; } 

        public  LoyaltyCard? LoyaltyCard { get; set; }
    }
}
