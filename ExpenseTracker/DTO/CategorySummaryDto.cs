namespace ExpenseTracker.DTOs
{
    public class CategorySummaryDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
}
