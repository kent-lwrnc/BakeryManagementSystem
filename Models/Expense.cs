using System;

namespace BakeryManagementSystem
{
    public class Expense
    {
        private int branchId;
        private DateTime date;
        private string description;
        private string category;
        private decimal amount;

        public Expense(int branchId, DateTime date, string description, string category, decimal amount)
        {
            this.branchId = branchId;
            this.date = date;
            this.description = description;
            this.category = category;
            this.amount = amount;
        }

        public int BranchId { get { return branchId; } }
        public DateTime Date { get { return date; } }
        public string Description { get { return description; } }
        public string Category { get { return category; } }
        public decimal Amount { get { return amount; } }
    }
}
