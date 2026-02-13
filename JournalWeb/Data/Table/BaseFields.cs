namespace JournalWeb.Data.Table;

public class BaseFields {
    public int Id { get; set; }
    
    public ApplicationUser Creator { get; set; }
    public string CreatorId { get; set; }
    
    public bool Active { get; set; } = true;
    public DateTime CreateDate { get; set; } = DateTime.UtcNow;
}