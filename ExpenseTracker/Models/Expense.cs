using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Expense
{
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [StringLength(250)]
    public string? Note { get; set; }

    // مفتاح خارجي يربط بالتصنيفات
    [Required]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
