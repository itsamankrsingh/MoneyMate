using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyMate.Domain.Dtos
{
    // Represents total expense per category for a month
    public class CategorySplitDto
    {
        public string Category { get; set; } = null!;  // Category name (Food, Rent, etc.)
        public decimal Total { get; set; }             // Total expense in that category
    }
}
