using JournalWeb.Data;
using JournalWeb.Data.Table;
using Microsoft.EntityFrameworkCore;

namespace JournalWeb.Components.Services;

public class DeltaTimesService {
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public DeltaTimesService(IDbContextFactory<ApplicationDbContext> dbFactory) {
        _dbFactory = dbFactory;
    }

    public async Task<List<DeltaTimes>> GetDeltaTimesByUser(string userId) {
        using var context = await _dbFactory.CreateDbContextAsync();
        return await context.DeltaTimes
            .Where(t => t.CreatorId == userId && t.Active) 
            .ToListAsync();
    }

    public async Task UpsertDeltaTimesAsync(DeltaTimes deltaTimes) {
        using var context = await _dbFactory.CreateDbContextAsync();
        if (deltaTimes.Id == 0) {
            context.DeltaTimes.Add(deltaTimes);
        }
        else {
            var existingEntry = context.ChangeTracker.Entries<DeltaTimes>()
                .FirstOrDefault(e => e.Entity.Id == deltaTimes.Id);
            
            if (existingEntry != null)
            {
                existingEntry.CurrentValues.SetValues(deltaTimes);
            }
            else
            {
                context.DeltaTimes.Attach(deltaTimes);
                context.Entry(deltaTimes).State = EntityState.Modified;
            }
        }

        await context.SaveChangesAsync();
    }

    public async Task DeleteNoteAsync(int deltaTimesId) {
        using var context = await _dbFactory.CreateDbContextAsync();
        var deltaTimes = await context.DeltaTimes.FindAsync(deltaTimesId);
        if (deltaTimes != null) {
            deltaTimes.Active = false;
            context.DeltaTimes.Update(deltaTimes);
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteNoteAsync(DeltaTimes deltaTimes) {
        using var context = await _dbFactory.CreateDbContextAsync();

        deltaTimes.Active = false;
        context.DeltaTimes.Update(deltaTimes);
        await context.SaveChangesAsync();
    } 
}