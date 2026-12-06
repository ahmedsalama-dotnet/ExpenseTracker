using System.ComponentModel.DataAnnotations;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    // علاقة One-to-Many مع Expenses
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
