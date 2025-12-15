using Microsoft.EntityFrameworkCore;
using Product_Api.DB;
using Product_Api.Models;

namespace Product_Api.Services
{
    
    public class ProductService:IProductService
    {

        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<tblProduct> GetByIdAsync(int productId)
        {
            return await _context.Products
                .Where(p => !p.IsDelete)
                .FirstOrDefaultAsync(p => p.ProductID == productId);

        }
        public async Task<List<tblProduct>> GetAllAsync()
        {

            return await _context.Products
                .Where(p=>!p.IsDelete)
                .ToListAsync();
        }
        public async Task AddAsync(tblProduct product)
        {
            var newProduct = new tblProduct
            {
                ProductName = product.ProductName,
                ProductDescription = product.ProductDescription,
                Price = product.Price,
                CreatedBy = "Yan Yan",
                CreatedDate = DateTime.Now,
                IsDelete = false
            };
             await _context.Products.AddAsync(newProduct);
            await _context.SaveChangesAsync();
        }

        public async Task<string> UpdateAsync(int productId, tblProduct product)
        {
            var existing = _context.Products.FirstOrDefault(p => p.ProductID == productId);

            if (existing == null)
                return "Product not found";


            existing.ProductName = product.ProductName;
            existing.ProductDescription = product.ProductDescription;
            existing.Price = product.Price;
            existing.ModifyBy = "Yan Yan";
            existing.ModifyDate = DateTime.Now;

            _context.Update(existing);
            await _context.SaveChangesAsync();


            return "Product updated successfully";
        }

        public async Task<bool> DeleteAsync(int productId)
        {
             var existing = _context.Products.FirstOrDefault(p => p.ProductID == productId);
            if (existing == null) return false;

            existing.ModifyBy = "Yan Yan";
            existing.ModifyDate = DateTime.Now;

            existing.IsDelete = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<tblProduct>> GetPagedAsync(int pageNumber)
        {
            int pageSize = 10;
            return await _context.Products
                    .Where(p => !p.IsDelete)                
                    .OrderBy(p => p.ProductID)              
                    .Skip((pageNumber - 1) * pageSize)      
                    .Take(pageSize)                         
                    .ToListAsync();
        }
    }
}
