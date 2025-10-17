using Piece_Of_Art.models;

namespace Piece_Of_Art.InterFace
{
    public interface IArtPieces:IGenricRepo<ArtPice>
    {
        public Task<List<ArtPice>> GetPieces();
        public Task<List<Category>> GetAllcatWArts();
        public Task<List<Customer>> distinctCustomer();
        public Task<List<Category>> summmary();
    }
}
