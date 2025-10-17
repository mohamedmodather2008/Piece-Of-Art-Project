using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Piece_Of_Art.Dto;
using Piece_Of_Art.InterFace;

namespace Piece_Of_Art.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoyaltyCardController : ControllerBase
    {
        private readonly ILoyaltyCard _db;
        public LoyaltyCardController(ILoyaltyCard db)
        {
            _db = db;

        }
        [HttpGet]
        public async Task<IActionResult> GetAllCards()
        {
            var r = await _db.GetCardsAsync();
            var rr = r.Select(c => new
            {
                Balance =c.Balance,
                CustomerName =c.Customer.Name,
            }).ToList();
            rr.OrderBy(z=>z.CustomerName).ToList();
            return Ok(rr);
        }
        [HttpPut("{id}")]
        public async Task <IActionResult> updateCards(int id,LoyaltyCardDto dto)
        {
            var rr =await _db.GetById(id);
           if(rr==null)
            {
                return NotFound();
            }    
            rr.Balance = dto.Balance;
            rr.CardNumber = dto.CardNumber;
            await _db.updateifcustomerexist(id, rr);
            return Ok(rr);
        }
    }
}
