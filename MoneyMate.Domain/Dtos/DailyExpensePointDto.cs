using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyMate.Domain.Dtos
{

    // Represents total expense for a single day
    public class DailyExpensePointDto
    {
        public DateTime Date { get; set; }      // The day
        public decimal Total { get; set; }      // Total expense that day
    }
}
