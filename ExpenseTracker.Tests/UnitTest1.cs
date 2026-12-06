using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ExpenseTracker;
using ExpenseTracker.Services;
using ExpenseTracker.DTOs;
using Xunit;

namespace ExpenseTracker.Tests
{
    public class ExpenseServiceTests
    {
        // دالة صغيرة لإنشاء DbContext في الذاكرة
        private ApplicationDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // كل Test له DB منفصل
                .Options;

            var ctx = new ApplicationDbContext(options);

            // Seed Data (إضافة بيانات أولية للتصنيفات مثلاً)
            ctx.Categories.Add(new Category { Id = 1, Name = "Food" });
            ctx.SaveChanges();

            return ctx;
        }

        [Fact] // ده معناه إن الميثود دي اختبار
        public async Task AddExpense_ShouldWork()
        {
            // Arrange
            var context = CreateInMemoryContext();
            var logger = new LoggerFactory().CreateLogger<ExpenseService>();
            var service = new ExpenseService(context, logger);

            var expense = new CreateExpenseDto
            {
                Amount = 50,
                Date = DateTime.Now,
                CategoryId = 1,
                Note = "Lunch"
            };

            // Act
            await service.AddAsync(expense);
            var list = await service.GetAllAsync();

            // Assert
            Assert.Single(list); // أتوقع إن فيه عنصر واحد
            Assert.Equal(50, list.First().Amount); // وأتوقع إن المبلغ = 50
        }
    }
}
