using JournalWeb.Data;
using JournalWeb.Data.Table;
using Microsoft.EntityFrameworkCore;
using Task = System.Threading.Tasks.Task;

namespace JournalWeb.Components.Services;

public class CategoryService {
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public CategoryService(IDbContextFactory<ApplicationDbContext> dbFactory) {
        _dbFactory = dbFactory;
    }

    public async Task<List<Category>> GetCategoriesByUserAndTypeAsync(string userId, CategoryType categoryType) {
        using var context = await _dbFactory.CreateDbContextAsync();
        return await context.Categories
            .Where(t => t.CreatorId == userId && t.Type == categoryType && t.Active)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task UpsertCategoryAsync(Category category, CategoryType categoryType) {
        
        category.Type = categoryType;
        
        using var context = await _dbFactory.CreateDbContextAsync();
        if (category.Id == 0) {
            context.Categories.Add(category);
        }
        else {
            context.Categories.Update(category);
        }

        await context.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int categoryId) {
        using var context = await _dbFactory.CreateDbContextAsync();
        var category = await context.Categories.FindAsync(categoryId);
        if (category != null) {
            category.Active = false;
            context.Categories.Update(category);
            await context.SaveChangesAsync();
        }
    }
    
    public async Task DeleteCategoryAsync(Category category) {
        using var context = await _dbFactory.CreateDbContextAsync(); 
        category.Active = false;
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }
}