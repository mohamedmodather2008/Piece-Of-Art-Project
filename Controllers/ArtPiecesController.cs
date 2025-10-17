using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Piece_Of_Art.Dto;
using Piece_Of_Art.InterFace;
using Piece_Of_Art.models;
using System.ComponentModel.DataAnnotations;

namespace Piece_Of_Art.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtPiecesController : ControllerBase
    {
        private readonly IArtPieces _db;
        private readonly ICategory _category;
        public ArtPiecesController(IArtPieces db, ICategory category)
        {
            _db = db;
            _category = category;
        }
        [HttpPost]
        public async Task<IActionResult> AddArtPiece(CreateArtPiecesDto dto)
        {
            var allids = await _category.GetCategorysids(dto.CategoryIds);
            ArtPice art = new ArtPice 
            {
             Description=dto.Description,
             Categories = allids,
            Price = dto.Price,
            Title = dto.Title,
            CustomerId = dto.CustomerId,
            
            };
            await _db.Add(art);
            return Ok(dto);
        }
        [HttpGet]
        public async Task <IActionResult> GetArts()
        {
            var r = await _db.GetPieces();
            var rr = r.Select(c => new
            {
                Title = c.Title,
                Description = c.Description,
                Price = c.Price,
                CustomerId = c.CustomerId,
                Category_Names = c.Categories.Select(c=>c.Name),
            })
            .OrderByDescending(c=>c.Price).ToList()
            .ToList();
            return Ok(rr);
        }
        [HttpGet("get All Category with Arts")]
        public async Task<IActionResult> GetAlls()
        {
            var r = await _db.GetAllcatWArts();
            var rr = r.Select(c => new
            {
                Name = c.Name,
                CountPieces = c.ArtPieces.Count,
                AveragePrice=c.ArtPieces.Average(c=>c.Price),
            }) .ToList();
            return Ok(rr);
        }
        [HttpGet("Distinct Customer")]
        public async Task<IActionResult> GetDistinct()
        {
            var r = await _db.distinctCustomer();
            var rr = r.Select(c => new
            {
                Name=c.Name,
                Phone=c.Phone,
                Email=c.Email,
               
            }).ToList();
            return Ok(rr);
        }
        [HttpGet("Summary")]
        public async Task<IActionResult> Summary()
        {
            var r = await _db.summmary();
            var rr = r.Select(v => new
            {
                CategoryName = v.Name,
                TotalRevenue = v.ArtPieces.Sum(c => c.Price),
                ArtPieces = v.ArtPieces.Select(z => new
                {
                Title=z.Title,
                Price=z.Price,
                    Description=z.Description,
                    CustomerName=z.Customer.Name,
                    LoyaltyCardNumber=z.Customer.LoyaltyCard.CardNumber,
                }).ToList()
            }).OrderByDescending(t=>t.TotalRevenue).ToList();
            return Ok(rr);
        }
    }
}
