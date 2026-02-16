namespace JournalWeb.Data.Table;

public class Event: BaseFields{
    public string Title { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public Category Category { get; set; } 
    public int? CategoryId { get; set; }  
    public bool IsTracking { get; set; }
    public bool IsCreatedFromEventsPage { get; set; }
    public List<DeltaTimes> DeltaTimesList { get; set; } = new List<DeltaTimes>();
    
    public Event() : base() { }
    
    public Event(Event other) : base(other) {
        if (other == null) return;

        this.Title = other.Title;
        this.Start = other.Start;
        this.End = other.End;
        this.CategoryId = other.CategoryId;
        this.Category = other.Category;
        this.IsTracking = other.IsTracking;
        this.IsCreatedFromEventsPage = other.IsCreatedFromEventsPage;
 
    }
}