using Piece_Of_Art.models;

namespace Piece_Of_Art.InterFace
{
    public interface ICategory:IGenricRepo<Category>
    {
        public Task<IEnumerable<Category>> GetCategorysWithArtPieces();
        public Task DeletifNoArtpieces(int id);
        public Task<Category> GetCategoryWitharte(int id);
        public Task<List<Category>> GetCategorysids(List<int> ids);
    }
}
