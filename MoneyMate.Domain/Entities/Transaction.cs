using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyMate.Domain.Entities
{
    // Represents a single money movement: either an income or an expense
    public class Transaction
    {
        // Primary Key - using Guid for uniqueness
        public Guid Id { get; set; }

        // Short description, e.g. "Zomato Order", "Office Salary"
        public string Title
        { 
            get; 
            set; 
        } = null!;

        // Amount of money for this transaction
        public decimal Amount { get; set; }

        // When it happened
        public DateTime Date { get; set; }

        // Income or Expense - enum in C#, integer in DB
        public TransactionType Type { get; set; }

        // Foreign key pointing to Category.Id
        public int CategoryId { get; set; }

        // Navigation property to access the Category object
        public Category Category { get; set; } = null!;

        // Optional note
        public string? Notes { get; set; }

        // When this record was created in the system
        public DateTime CreatedAt { get; set; }
    }
}
