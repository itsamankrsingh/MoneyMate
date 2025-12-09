using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace MoneyMate.Domain.Entities
{
    // Represents a category like Food, Rent, Salary etc.
    public class Category
    {
        // Primary Key
        public int Id
        {
            get; 
            set; 
        }

        // Category name, e.g. "Food", "Rent"
        public string Name { get; set; } = null!;

        // Income or Expense
        public TransactionType Type { get; set; }

        // Navigation property: one category can have many transactions
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
