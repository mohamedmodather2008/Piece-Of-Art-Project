using System.ComponentModel.DataAnnotations;

namespace Piece_Of_Art.Dto
{
    public class CategoryDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
    }
}
