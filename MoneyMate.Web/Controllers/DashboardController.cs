using Microsoft.AspNetCore.Mvc;
using MoneyMate.Domain.Dtos;
using MoneyMate.Web.Models;

namespace MoneyMate.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Dashboard/Index?month=2025-01
        public async Task<IActionResult> Index(string? month)
        {
            // If no month specified, use current month in yyyy-MM format
            var selectedMonth = string.IsNullOrWhiteSpace(month)
                ? DateTime.UtcNow.ToString("yyyy-MM")
                : month;

            var client = _httpClientFactory.CreateClient("MoneyMateApi");

            // Call API endpoints
            var summary = await client
                .GetFromJsonAsync<MonthlySummaryDto>($"api/dashboard/summary?month={selectedMonth}");

            var daily = await client
                .GetFromJsonAsync<List<DailyExpensePointDto>>($"api/dashboard/daily-expenses?month={selectedMonth}");

            var split = await client
                .GetFromJsonAsync<List<CategorySplitDto>>($"api/dashboard/category-split?month={selectedMonth}");

            var vm = new DashboardViewModel
            {
                SelectedMonth = selectedMonth,
                Summary = summary ?? new MonthlySummaryDto { Month = selectedMonth },
                DailyExpenses = daily ?? new List<DailyExpensePointDto>(),
                CategorySplit = split ?? new List<CategorySplitDto>()
            };

            return View(vm);
        }
    }
}
