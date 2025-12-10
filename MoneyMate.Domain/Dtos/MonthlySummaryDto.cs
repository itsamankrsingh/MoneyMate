using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyMate.Domain.Dtos
{
    // Represents total income & expense for a given month
    public class MonthlySummaryDto
    {
        public string Month { get; set; } = null!;   // "2025-01"
        public decimal TotalIncome { get; set; }     // Sum of all income
        public decimal TotalExpense { get; set; }    // Sum of all expenses

        // Convenience property
        public decimal Net => TotalIncome - TotalExpense;
    }
}
