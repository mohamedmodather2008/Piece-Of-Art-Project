using Piece_Of_Art.models;

namespace Piece_Of_Art.InterFace
{
    public interface ICustomer:IGenricRepo<Customer>
    {
        public Task<List<Customer>> GetCustomerWithDetails();
    }
}
