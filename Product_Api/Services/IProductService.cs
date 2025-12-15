using Product_Api.Models;

namespace Product_Api.Services
{
    public interface IProductService
    {
        Task<tblProduct> GetByIdAsync(int productId);
        Task<List<tblProduct>> GetAllAsync();
        Task AddAsync(tblProduct product);

        Task<string> UpdateAsync(int productId,tblProduct product);

        Task<bool> DeleteAsync(int productId);

        Task<List<tblProduct>> GetPagedAsync(int pageNumber);




    }
}
