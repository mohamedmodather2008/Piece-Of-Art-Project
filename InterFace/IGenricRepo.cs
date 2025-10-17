namespace Piece_Of_Art.InterFace
{
    public interface IGenricRepo<T> where T : class
    {
        public Task Add(T item);
        public Task Delete(int id);

        public Task<T> GetById(int id);

        public Task<List<T>> GetAll();
        public Task Update(T item);
    }
}
