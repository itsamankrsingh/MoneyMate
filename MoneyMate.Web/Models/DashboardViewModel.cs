using MoneyMate.Domain.Dtos;

namespace MoneyMate.Web.Models
{
    // Combines everything the Dashboard view needs
    public class DashboardViewModel
    {
        public string SelectedMonth { get; set; } = null!;  // e.g. "2025-01"

        public MonthlySummaryDto Summary { get; set; } = new MonthlySummaryDto();
        public List<DailyExpensePointDto> DailyExpenses { get; set; } = [];
        public List<CategorySplitDto> CategorySplit { get; set; } = [];
    }
}
