using Microsoft.EntityFrameworkCore;
using Piece_Of_Art.InterFace;
using Piece_Of_Art.models;

namespace Piece_Of_Art.Repo
{
    public class CategoryRepo : GenricRepo<Category>, ICategory
    {
        private readonly AppDbContxt _db;
        public CategoryRepo(AppDbContxt db) : base(db)
        {
            _db = db;
        }

        public async Task DeletifNoArtpieces(int id)
        {
            var r = await _db.categories.FindAsync(id);
            if (r != null) 
            {
            _db.categories.Remove(r);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<Category>> GetCategorysids(List<int> ids)
        {
             var r =await _db.categories.Where(c=>ids.Contains(c.Id)).ToListAsync();
            return r;
        }

        public async Task<IEnumerable<Category>> GetCategorysWithArtPieces()
        {
              var r =await _db.categories.Include(c=> c.ArtPieces).ToListAsync();
            return r;
        }

        public async Task<Category> GetCategoryWitharte(int id)
        {
            return await _db.categories.Include(c=>c.ArtPieces).FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
