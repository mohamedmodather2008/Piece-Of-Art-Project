using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Piece_Of_Art.models
{
    public class ArtPice
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "السعر يجب أن يكون قيمة موجبة")]
        public decimal Price { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public  Customer? Customer { get; set; }

        public  ICollection<Category>? Categories { get; set; }
    }
}
