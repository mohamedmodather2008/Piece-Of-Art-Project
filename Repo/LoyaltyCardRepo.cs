using Microsoft.EntityFrameworkCore;
using Piece_Of_Art.InterFace;
using Piece_Of_Art.models;

namespace Piece_Of_Art.Repo
{
    public class LoyaltyCardRepo : GenricRepo<LoyaltyCard>, ILoyaltyCard
    {
        private readonly AppDbContxt _db;
        public LoyaltyCardRepo(AppDbContxt db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<LoyaltyCard>> GetCardsAsync()
        {
            var r = await _db.loyaltyCards.Include(x=>x.Customer).Where(c=>c.Balance>0).ToListAsync();
            return r;
        }

        public async Task updateifcustomerexist(int id, LoyaltyCard loyaltyCard)
        {

            var r = await _db.loyaltyCards.FirstOrDefaultAsync(c => c.CustomerId == loyaltyCard.CustomerId);
            if (r != null) 
            {
            _db.loyaltyCards.Update(r);
                await _db.SaveChangesAsync();
            
            }
        }
    }
}
