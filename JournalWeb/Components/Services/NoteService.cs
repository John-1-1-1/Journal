using JournalWeb.Components.Journal.Note;
using JournalWeb.Data;
using JournalWeb.Data.Table;
using Microsoft.EntityFrameworkCore;

namespace JournalWeb.Components.Services;

public class NoteService {
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public NoteService(IDbContextFactory<ApplicationDbContext> dbFactory) {
        _dbFactory = dbFactory;
    }
    
    public async Task<List<Note>> GetNoteByUser(string userId) {
        using var context = await _dbFactory.CreateDbContextAsync();
        return await context.Notes
            .Where(t => t.CreatorId == userId && t.Active)
            .Include(t => t.Category)
            .ToListAsync();
    }
    
    public async Task UpsertNoteAsync(Note note) {
        using var context = await _dbFactory.CreateDbContextAsync();
        if (note.Id == 0) {
            context.Notes.Add(note);
        }
        else {
            context.Notes.Update(note);
        }
        await context.SaveChangesAsync();
    }
    
    public async Task DeleteNoteAsync(int noteId) {
        using var context = await _dbFactory.CreateDbContextAsync();
        var note = await context.Notes.FindAsync(noteId);
        if (note != null) {
            note.Active = false;
            context.Notes.Update(note);
            await context.SaveChangesAsync();
        }
    }
    
    public async Task DeleteNoteAsync(Note note) {
        using var context = await _dbFactory.CreateDbContextAsync(); 
         
        note.Active = false;
        context.Notes.Update(note);
        await context.SaveChangesAsync();
    }
    
    public async Task DeleteCategoryAsync(Note note) {
        using var context = await _dbFactory.CreateDbContextAsync(); 
        note.Active = false;
        context.Notes.Update(note);
        await context.SaveChangesAsync();
    }
}