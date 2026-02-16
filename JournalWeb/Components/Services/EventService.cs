using JournalWeb.Data;
using JournalWeb.Data.Table;
using Microsoft.EntityFrameworkCore;

namespace JournalWeb.Components.Services;

public class EventService {
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public EventService(IDbContextFactory<ApplicationDbContext> dbFactory) {
        _dbFactory = dbFactory;
    }

    public async Task<List<Event>> GetEventByUser(string userId) {
        using var context = await _dbFactory.CreateDbContextAsync();
        return await context.Event
            .Where(t => t.CreatorId == userId && t.Active)
            .Include(t => t.Category)
            .Include(t => t.DeltaTimesList)
            .ToListAsync();
    }

    public async Task UpsertEventAsync(Event @event) {
        using var context = await _dbFactory.CreateDbContextAsync();
        if (@event.Id == 0) {
            context.Event.Add(@event);
        }
        else {
            context.Event.Update(@event);
        }

        await context.SaveChangesAsync();
    }

    public async Task DeleteEventAsync(int eventId) {
        using var context = await _dbFactory.CreateDbContextAsync();
        var eEvent = await context.Event.FindAsync(eventId);
        if (eEvent != null) {
            eEvent.Active = false;
            context.Event.Update(eEvent);
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteEventAsync(Event eEvent) {
        using var context = await _dbFactory.CreateDbContextAsync();
        eEvent.Active = false;
        context.Event.Update(eEvent);
        await context.SaveChangesAsync();
    }

    public async void ToggleTracker(Event eventItem, string UserId) {
        using var context = await _dbFactory.CreateDbContextAsync();
        
        eventItem.IsTracking = !eventItem.IsTracking;

        if (eventItem.IsTracking) {
            eventItem.DeltaTimesList.Add(new DeltaTimes() {
                StartDate = DateTime.Now,
                CreatorId = UserId,
            });
        }else {
            foreach (var deltaTimes in eventItem.DeltaTimesList) {
                deltaTimes.EndDate = DateTime.Now;
            }
            context.DeltaTimes.UpdateRange(eventItem.DeltaTimesList);
        }
        context.Event.Update(eventItem);
        await context.SaveChangesAsync();
        
    }
}