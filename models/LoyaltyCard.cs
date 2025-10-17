using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Piece_Of_Art.models
{
    public class LoyaltyCard
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string CardNumber { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "الرصيد يجب أن يكون قيمة موجبة أو صفر")]
        public decimal Balance { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public  Customer? Customer { get; set; }
    }
}
