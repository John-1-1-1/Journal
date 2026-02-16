namespace JournalWeb.Data.Table;

public class DeltaTimes : BaseFields {  
    public int EventId { get; set; }
    public Event Event { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsDeleted { get; set; } = false;
    public string? Description { get; set; }

    public DeltaTimes() { }
    
    public DeltaTimes(DeltaTimes other) : base(other) {
        if (other == null) return;
 
        EventId = other.EventId;
        Event = other.Event;
        StartDate = other.StartDate;
        EndDate = other.EndDate;
        IsDeleted = other.IsDeleted;
        Description = other.Description;
    }
}