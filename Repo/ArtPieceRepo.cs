using Microsoft.EntityFrameworkCore;
using Piece_Of_Art.InterFace;
using Piece_Of_Art.models;

namespace Piece_Of_Art.Repo
{
    public class ArtPieceRepo : GenricRepo<ArtPice>, IArtPieces
    {
        private readonly AppDbContxt _db;
        public ArtPieceRepo(AppDbContxt db) : base(db)
        {
            _db = db;
        }

        public async Task<List<Customer>> distinctCustomer()
        {
           var r= await _db.customers.Include(v=>v.ArtPieces).Where(v=>v.ArtPieces.Count() > 0).Distinct().ToListAsync();
            return r;
        }

        public async Task<List<Category>> GetAllcatWArts()
        {
            var r = await _db.categories.Include(b=>b.ArtPieces).ToListAsync();
            return r;
        }

        public async Task<List<ArtPice>> GetPieces()
        {
            var r = await _db.artPice.Include(z => z.Categories).Include(v => v.Customer).ToListAsync();
            return r;
        }

        public async Task<List<Category>> summmary()
        {
            var r = await _db.categories.Include(c => c.ArtPieces).ThenInclude(c => c.Customer).ThenInclude(v => v.LoyaltyCard).ToListAsync();
             
            return r;
        }
    }
}
