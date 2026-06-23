using Microsoft.EntityFrameworkCore;
using THLTW_B2.DataAccess;
using THLTW_B2.Models;
using THLTW_B2.Repositories;

namespace THLTW_B2.Repositories
{
    public class EFCategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public EFCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Products) // Load danh sách sản phẩm liên quan
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category != null)
            {
                // Prevent deleting the default category to avoid infinite loops
                if (category.Name == "Chưa phân loại")
                {
                    return;
                }

                var defaultCategory = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Name == "Chưa phân loại");

                if (defaultCategory == null)
                {
                    defaultCategory = new Category { Name = "Chưa phân loại" };
                    _context.Categories.Add(defaultCategory);
                    await _context.SaveChangesAsync(); // Fetch Id
                }

                if (category.Products != null && category.Products.Any())
                {
                    var productsToMove = category.Products.ToList();
                    category.Products.Clear(); // Detach products from the category to prevent cascade delete by EF Core tracker

                    foreach (var product in productsToMove)
                    {
                        product.CategoryId = defaultCategory.Id;
                        product.Category = defaultCategory;
                    }
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
        }
    }
}
