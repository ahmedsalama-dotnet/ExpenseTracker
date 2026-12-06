using ExpenseTracker.DTOs;

namespace ExpenseTracker.Services
{
    public interface IExpenseService
    {
        Task<List<ExpenseDto>> GetAllAsync();
        Task<List<ExpenseDto>> GetExpensesAsync(string? q = null, int? categoryId = null, DateTime? from = null, DateTime? to = null);
        Task<ExpenseDto?> GetByIdAsync(int id);
        Task AddAsync(CreateExpenseDto dto);
        Task UpdateAsync(int id, CreateExpenseDto dto);
        Task DeleteAsync(int id);
    }
}
