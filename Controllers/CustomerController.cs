using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Piece_Of_Art.InterFace;
using System.ComponentModel.DataAnnotations;

namespace Piece_Of_Art.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomer _db;
        public CustomerController(ICustomer db)
        {
            _db = db;
            
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCustomerDetails()
        {
            var r = await _db.GetCustomerWithDetails();
            var rr = r.Select(c => new
            {
                Email = c.Email,
                Phone = c.Phone,
                Name = c.Name,
                CountArtpieces = c.ArtPieces.Count(),
                LoyyaltyCardInfo = new
                {
                    CardNumber = c.LoyaltyCard.CardNumber,
                    Balance =c.LoyaltyCard.Balance,
                }

            }).ToList();
            rr.OrderByDescending(c => c.CountArtpieces);
            return Ok(rr);
        }
    }
}
