using System.ComponentModel.DataAnnotations;

namespace Piece_Of_Art.models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public  ICollection<ArtPice>? ArtPieces { get; set; } 
    }
}
