using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Piece_Of_Art.Dto
{
    [Index(nameof(CardNumber),IsUnique =true)]
    public class LoyaltyCardDto
    {
        [Required]
        [StringLength(50)]
        public string CardNumber { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "الرصيد يجب أن يكون قيمة موجبة أو صفر")]
        public decimal Balance { get; set; }
    }
}
