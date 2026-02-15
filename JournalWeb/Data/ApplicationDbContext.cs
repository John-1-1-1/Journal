using JournalWeb.Data.Table;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JournalWeb.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options) {
    
    public DbSet<Category> Categories { get; set; }
    public DbSet<TodoTask> Tasks { get; set; }
    
    public DbSet<DeltaTimes> DeltaTimes { get; set; }
    public DbSet<Note> Notes { get; set; }
    public DbSet<Event> Event { get; set; }
}