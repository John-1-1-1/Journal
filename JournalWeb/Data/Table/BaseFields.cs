namespace JournalWeb.Data.Table;

public class BaseFields {
    public int Id { get; set; }
    
    public ApplicationUser Creator { get; set; }
    public string CreatorId { get; set; }
    
    public bool Active { get; set; } = true;
    public DateTime CreateDate { get; set; } = DateTime.UtcNow;
    
    public BaseFields() { }
    
    public BaseFields(BaseFields other) {
        if (other == null) return;

        this.Id = other.Id;
        this.CreatorId = other.CreatorId;
        this.Creator = other.Creator; // Ссылка на того же пользователя
        this.Active = other.Active;
        // Id и CreateDate обычно не копируются для новых записей
    }
}