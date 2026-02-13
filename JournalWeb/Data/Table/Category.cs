using System.ComponentModel.DataAnnotations;

namespace JournalWeb.Data.Table;

public class Category : BaseFields { 
    [Required(ErrorMessage = "Пожалуйста, введите название категории.")]
    public required string Name { get; set; }
    [Required(ErrorMessage = "Выберите цвет для категории, чтобы ее было проще найти.")]
    public required string Color { get; set; } 
}