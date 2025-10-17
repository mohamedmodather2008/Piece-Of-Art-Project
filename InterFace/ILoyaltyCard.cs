using Piece_Of_Art.models;

namespace Piece_Of_Art.InterFace
{
    public interface ILoyaltyCard:IGenricRepo<LoyaltyCard>
    {
        public Task<IEnumerable<LoyaltyCard>> GetCardsAsync();
        public Task updateifcustomerexist(int id ,LoyaltyCard loyaltyCard);

    }
}
