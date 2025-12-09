using Microsoft.AspNetCore.Mvc;
using MoneyMate.Domain.Dtos;
using MoneyMate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MoneyMate.Data;


namespace MoneyMate.API.Controllers
{
    [ApiController]                         // Tells ASP.NET this is an API controller
    [Route("api/[controller]")]             // Route becomes /api/transactions
    public class TransactionsController : Controller
    {
        private readonly MoneyMateDbContext _db;

        // DbContext injected via constructor
        public TransactionsController(MoneyMateDbContext db)
        {
            _db = db;
        }

        // GET: api/transactions?month=2025-01
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> Get([FromQuery] string? month)
        {
            // Start with all transactions, include Category for CategoryName
            var query = _db.Transactions
                .Include(t => t.Category)
                .AsQueryable();

            // If month is provided, filter by that month
            if (!string.IsNullOrWhiteSpace(month) && DateTime.TryParse(month + "-01", out var monthDate))
            {
                var start = new DateTime(monthDate.Year, monthDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                var end = start.AddMonths(1);

                query = query.Where(t => t.Date >= start && t.Date < end);
            }

            // Project entities to DTOs
            var result = await query
                .OrderByDescending(t => t.Date)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Amount = t.Amount,
                    Date = t.Date,
                    Type = t.Type,                  // enum in C#, int in DB
                    CategoryId = t.CategoryId,
                    CategoryName = t.Category.Name,
                    Notes = t.Notes
                })
                .ToListAsync();

            return Ok(result);
        }

        // POST: api/transactions
        [HttpPost]
        public async Task<ActionResult<TransactionDto>> Post([FromBody] CreateTransactionRequest request)
        {
            // Map request to entity
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Amount = request.Amount,
                Date = DateTime.UtcNow,
                Type = request.Type,
                CategoryId = request.CategoryId,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();

            // Load category name for response
            var category = await _db.Categories.FindAsync(request.CategoryId);

            var dto = new TransactionDto
            {
                Id = transaction.Id,
                Title = transaction.Title,
                Amount = transaction.Amount,
                Date = transaction.Date,
                Type = transaction.Type,
                CategoryId = transaction.CategoryId,
                CategoryName = category?.Name ?? string.Empty,
                Notes = transaction.Notes
            };

            return CreatedAtAction(nameof(Get), new { id = transaction.Id }, dto);
        }

        // DELETE: api/transactions/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            // Find transaction by id
            var transaction = await _db.Transactions.FindAsync(id);
            if (transaction == null)
                return NotFound();

            _db.Transactions.Remove(transaction);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
