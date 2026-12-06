using ExpenseTracker.DTOs;
using ExpenseTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ExpensesController : Controller
{
    private readonly IExpenseService _expenseService;
    private readonly ApplicationDbContext _context; // لإنشاء قائمة التصنيفات للـ View

    public ExpensesController(IExpenseService expenseService, ApplicationDbContext context)
    {
        _expenseService = expenseService;
        _context = context;
    }

    public async Task<IActionResult> Index(string q, int? categoryId, DateTime? from, DateTime? to)
    {
        var list = await _expenseService.GetExpensesAsync(q,categoryId,from,to);
        ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Expense expense)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _context.Categories.AsNoTracking().ToListAsync();
            return View(expense);
        }

        var dto = new CreateExpenseDto
        {
            Amount = expense.Amount,
            Date = expense.Date,
            CategoryId = expense.CategoryId,
            Note = expense.Note
        };

        await _expenseService.AddAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // Edit, Delete => نفس الفكرة (استدعاء service)
}
