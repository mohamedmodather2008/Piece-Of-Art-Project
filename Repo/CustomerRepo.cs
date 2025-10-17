using Microsoft.EntityFrameworkCore;
using Piece_Of_Art.InterFace;
using Piece_Of_Art.models;

namespace Piece_Of_Art.Repo
{
    public class CustomerRepo : GenricRepo<Customer>, ICustomer
    {
        private readonly AppDbContxt _db;
        public CustomerRepo(AppDbContxt db) : base(db)
        {
            _db = db;
        }

        public async Task<List<Customer>> GetCustomerWithDetails()
        {
            var r = await _db.customers
                .Include(x => x.LoyaltyCard)
                .Include(v => v.ArtPieces)
                .ToListAsync();
            return r;
        }
    }
}
