namespace JournalWeb.Data.Table;

public class Note: BaseFields { 
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    
    public Category Category { get; set; }
    public int CategoryId { get; set; }
    
    public DateTime Date { get; set; } = DateTime.Now;
    
}
