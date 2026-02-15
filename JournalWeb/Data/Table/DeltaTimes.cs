namespace JournalWeb.Data.Table;

public class DeltaTimes : BaseFields {  
    public int EventId { get; set; }
    public Event Event { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsDeleted { get; set; } = false;
}