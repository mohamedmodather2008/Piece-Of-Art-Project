using System.ComponentModel.DataAnnotations;

namespace Piece_Of_Art.Dto
{
    public class CustomerDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

    }
}
