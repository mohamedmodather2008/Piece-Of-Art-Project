using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Piece_Of_Art.InterFace;
using System.Reflection;

namespace Piece_Of_Art.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategory _db;
        public CategoryController(ICategory db)
        {
            _db = db;
            
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCategoreys()
        {
            var r = await _db.GetCategorysWithArtPieces();
            var rr = r.Select(c => new
            {
                CategoryName=c.Name,
                countArtPieses =c.ArtPieces.Count,
                ArtPiecesDetails= c.ArtPieces.Select(z => new
                {
                    Title = z.Title,
                    price=z.Price,
                    Description=z.Description,
                }).ToList(),
            }).ToList();
            rr.OrderByDescending(c=>c.countArtPieses).ToList();
            return Ok( rr);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletifnopieces(int id) 
        {
        var r = await _db.GetCategoryWitharte(id);
            if (r == null)
            {
                return BadRequest();
            }
            if (!r.ArtPieces.Any()) 
            {
            await _db.DeletifNoArtpieces(id);
                return Ok( r );
            

            }
            return BadRequest();
        
        }
    }
}
