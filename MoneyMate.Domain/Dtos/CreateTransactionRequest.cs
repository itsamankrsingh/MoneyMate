using MoneyMate.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyMate.Domain.Dtos
{
    public class CreateTransactionRequest
    {
        public string Title 
        {
            get; 
            set; 
        } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        public int CategoryId { get; set; }
        public string? Notes { get; set; }
    }
}
