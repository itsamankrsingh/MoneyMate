using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoneyMate.Data;
using MoneyMate.Domain.Dtos;
using MoneyMate.Domain.Entities;

namespace MoneyMate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly MoneyMateDbContext _db;

        public DashboardController(MoneyMateDbContext db)
        {
            _db = db;
        }

        // ===========================
        // 1) Monthly Summary Endpoint
        // GET: api/dashboard/summary?month=2025-01
        // ===========================
        [HttpGet("summary")]
        public async Task<ActionResult<MonthlySummaryDto>> GetMonthlySummary([FromQuery] string month)
        {
            if (string.IsNullOrWhiteSpace(month) || !DateTime.TryParse(month + "-01", out var monthDate))
            {
                return BadRequest("Month must be in format yyyy-MM, e.g. 2025-01");
            }

            // Start and end of month in UTC (to keep Npgsql happy)
            var start = new DateTime(monthDate.Year, monthDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var end = start.AddMonths(1);

            // Filter all transactions for that month
            var monthlyTransactions = await _db.Transactions
                .Where(t => t.Date >= start && t.Date < end)
                .ToListAsync();

            var totalIncome = monthlyTransactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            var totalExpense = monthlyTransactions
                .Where(t => t.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            var dto = new MonthlySummaryDto
            {
                Month = month,
                TotalIncome = totalIncome,
                TotalExpense = totalExpense
            };

            return Ok(dto);
        }

        // ==================================
        // 2) Daily Expense Endpoint
        // GET: api/dashboard/daily-expenses?month=2025-01
        // ==================================
        [HttpGet("daily-expenses")]
        public async Task<ActionResult<IEnumerable<DailyExpensePointDto>>> GetDailyExpenses([FromQuery] string month)
        {
            if (string.IsNullOrWhiteSpace(month) || !DateTime.TryParse(month + "-01", out var monthDate))
            {
                return BadRequest("Month must be in format yyyy-MM, e.g. 2025-01");
            }

            var start = new DateTime(monthDate.Year, monthDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var end = start.AddMonths(1);

            // Only expenses, grouped by date
            var dailyExpenses = await _db.Transactions
                .Where(t => t.Type == TransactionType.Expense &&
                            t.Date >= start && t.Date < end)
                .GroupBy(t => t.Date.Date)               // group by date only
                .Select(g => new DailyExpensePointDto
                {
                    Date = g.Key,
                    Total = g.Sum(t => t.Amount)
                })
                .OrderBy(p => p.Date)
                .ToListAsync();

            return Ok(dailyExpenses);
        }

        // =========================================
        // 3) Category Split Endpoint
        // GET: api/dashboard/category-split?month=2025-01
        // =========================================
        [HttpGet("category-split")]
        public async Task<ActionResult<IEnumerable<CategorySplitDto>>> GetCategorySplit([FromQuery] string month)
        {
            if (string.IsNullOrWhiteSpace(month) || !DateTime.TryParse(month + "-01", out var monthDate))
            {
                return BadRequest("Month must be in format yyyy-MM, e.g. 2025-01");
            }

            var start = new DateTime(monthDate.Year, monthDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var end = start.AddMonths(1);

            // Expenses grouped by category
            var categorySplit = await _db.Transactions
                .Include(t => t.Category)
                .Where(t => t.Type == TransactionType.Expense &&
                            t.Date >= start && t.Date < end)
                .GroupBy(t => t.Category.Name)
                .Select(g => new CategorySplitDto
                {
                    Category = g.Key,
                    Total = g.Sum(t => t.Amount)
                })
                .OrderByDescending(c => c.Total)
                .ToListAsync();

            return Ok(categorySplit);
        }
    }
}
