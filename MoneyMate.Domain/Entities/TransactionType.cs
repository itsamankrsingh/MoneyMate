using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyMate.Domain.Entities
{
    // This enum represents whether a transaction is Income or Expense.
    public enum TransactionType
    {
        Income = 1,  // Will be stored as 1 in DB
        Expense = 2  // Will be stored as 2 in DB
    }
}
