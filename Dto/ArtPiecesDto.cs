using System.ComponentModel.DataAnnotations;

namespace Piece_Of_Art.Dto
{
    public class ArtPiecesDto
    {

        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "السعر يجب أن يكون قيمة موجبة")]
        public decimal Price { get; set; }
    }
    public class CreateArtPiecesDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "السعر يجب أن يكون قيمة موجبة")]
        public decimal Price { get; set; }

        public int CustomerId { get; set; }

        public List<int> CategoryIds { get; set; }
    }
}
