
using ExpenseTracker.DTOs;

using ExpenseTracker.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ExpenseService> _logger;

        public ExpenseService(ApplicationDbContext context, ILogger<ExpenseService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ExpenseDto>> GetAllAsync()
        {
            return await _context.Expenses
                .Include(e => e.Category)
                .Select(e => new ExpenseDto
                {
                    Id = e.Id,
                    Amount = e.Amount,
                    Category = e.Category.Name,
                    Date = e.Date,
                    Note = e.Note
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<List<ExpenseDto>> GetExpensesAsync(string? q = null, int? categoryId = null, DateTime? from = null, DateTime? to = null)
        {
            var query = _context.Expenses
                .Include(e => e.Category)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(e => (e.Note != null && e.Note.Contains(q)) || e.Category.Name.Contains(q));

            if (categoryId.HasValue)
                query = query.Where(e => e.CategoryId == categoryId.Value);

            if (from.HasValue)
                query = query.Where(e => e.Date >= from.Value);

            if (to.HasValue)
                query = query.Where(e => e.Date <= to.Value);

            return query
                .Select(e => new ExpenseDto
                {
                    Id = e.Id,
                    Amount = e.Amount,
                    Category = e.Category.Name,
                    Date = e.Date,
                    Note = e.Note
                })
                .ToListAsync();
        }

        public async Task<ExpenseDto?> GetByIdAsync(int id)
        {
            return await _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.Id == id)
                .Select(e => new ExpenseDto
                {
                    Id = e.Id,
                    Amount = e.Amount,
                    Category = e.Category.Name,
                    Date = e.Date,
                    Note = e.Note
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(CreateExpenseDto dto)
        {
            if (dto.Amount <= 0)
                throw new ArgumentException("Amount must be greater than 0");

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
                throw new InvalidOperationException("Category not found");

            var expense = new Expense
            {
                Amount = dto.Amount,
                Date = dto.Date,
                CategoryId = dto.CategoryId,
                Note = dto.Note
            };

            try
            {
                await _context.Expenses.AddAsync(expense);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Expense added successfully. Id={Id}", expense.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add expense Amount={Amount}", dto.Amount);
                throw;
            }
        }

        public async Task UpdateAsync(int id, CreateExpenseDto dto)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null) throw new KeyNotFoundException("Expense not found");

            expense.Amount = dto.Amount;
            expense.Date = dto.Date;
            expense.CategoryId = dto.CategoryId;
            expense.Note = dto.Note;

            _context.Expenses.Update(expense);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null) throw new KeyNotFoundException("Expense not found");

            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
        }
    }
}
