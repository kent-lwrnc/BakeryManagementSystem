using System;
using System.Collections.Generic;

namespace BakeryManagementSystem
{
    public class ExpenseManager
    {
        private const string FileName = "expenses.csv";
        private List<Expense> expenses = new List<Expense>();
        private string[] categories = { "Ingredients", "Utilities", "Supplies", "Other" };

        public void AddExpense(int branchId)
        {
            Console.WriteLine("--- Add Expense ---");
            Console.WriteLine("Categories:");
            for (int i = 0; i < categories.Length; i++)
            {
                Console.WriteLine("  " + (i + 1) + ". " + categories[i]);
            }
            int choice = Input.ReadInt("Choose a category: ", 1, categories.Length);
            string description = Input.ReadString("Description (e.g. 1 sack of flour): ");
            decimal amount = Input.ReadDecimal("Amount: ", 0.01m);
            expenses.Add(new Expense(branchId, DateTime.Today, description, categories[choice - 1], amount));
            Console.WriteLine("Expense recorded: " + description + " - " + Money.Format(amount));
        }

        public void AddExpense(int branchId, DateTime date, string description, string category, decimal amount)//
        {
            expenses.Add(new Expense(branchId, date, description, category, amount));
        }

        public void ViewExpenses(DateTime date, int branchId)
        {
            Console.WriteLine("--- Expenses on " + date.ToString("MMMM dd, yyyy") + " ---");
            List<string[]> rows = new List<string[]>();
            decimal total = 0;
            Dictionary<string, decimal> byCategory = new Dictionary<string, decimal>();
            foreach (Expense e in expenses)
            {
                if (e.Date.Date != date.Date || e.BranchId != branchId)
                {
                    continue;
                }
                total += e.Amount;
                rows.Add(new string[] { e.Date.ToString("HH:mm"), Text.Fit(e.Category, 14), Text.Fit(e.Description, 30), e.Amount.ToString("N2") });
                if (byCategory.ContainsKey(e.Category))
                {
                    byCategory[e.Category] += e.Amount;
                }
                else
                {
                    byCategory[e.Category] = e.Amount;
                }
            }
            if (rows.Count == 0)
            {
                Console.WriteLine("No expenses were recorded on this date.");
                return;
            }
            rows.Add(new string[] { "", "TOTAL", "", total.ToString("N2") });
            TableDisplay.Print(new string[] { "Time", "Category", "Description", "Amount" }, rows, new bool[] { false, false, false, true });

            Console.WriteLine("By category:");
            List<string[]> catRows = new List<string[]>();
            foreach (KeyValuePair<string, decimal> pair in byCategory)
            {
                catRows.Add(new string[] { pair.Key, pair.Value.ToString("N2") });
            }
            TableDisplay.Print(new string[] { "Category", "Amount" }, catRows, new bool[] { false, true });
        }

        public int RemoveBranchExpenses(int branchId)
        {
            int removed = 0;
            for (int i = expenses.Count - 1; i >= 0; i--)
            {
                if (expenses[i].BranchId == branchId)
                {
                    expenses.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }

        public decimal GetTotalExpenses(DateTime date, int branchId)
        {
            decimal total = 0;
            foreach (Expense e in expenses)
            {
                if (e.Date.Date == date.Date && e.BranchId == branchId)
                {
                    total += e.Amount;
                }
            }
            return total;
        }

        public decimal ComputeDailyProfit(DateTime date, int branchId, decimal totalSales)
        {
            return totalSales - GetTotalExpenses(date, branchId);
        }

        public void ViewDailyProfit(DateTime date, int branchId, decimal totalSales)
        {
            decimal totalExpenses = GetTotalExpenses(date, branchId);
            decimal profit = ComputeDailyProfit(date, branchId, totalSales);
            Console.WriteLine("--- Profit estimate for " + date.ToString("MMMM dd, yyyy") + " ---");
            List<string[]> rows = new List<string[]>();
            rows.Add(new string[] { "Total sales", totalSales.ToString("N2") });
            rows.Add(new string[] { "Total expenses", totalExpenses.ToString("N2") });
            rows.Add(new string[] { "Estimated profit", profit.ToString("N2") });
            TableDisplay.Print(new string[] { "", "PHP" }, rows, new bool[] { false, true });
        }

        public void Save()
        {
            List<string> lines = new List<string>();
            foreach (Expense e in expenses)
            {
                lines.Add(FileHandler.JoinFields(
                    FileHandler.FormatDate(e.Date),
                    e.BranchId.ToString(),
                    e.Description,
                    e.Category,
                    FileHandler.FormatDecimal(e.Amount)));
            }
            FileHandler.WriteLines(FileName, lines);
        }

        public void Load()
        {
            expenses.Clear();
            int skipped = 0;
            foreach (string line in FileHandler.ReadLines(FileName))
            {
                List<string> f = FileHandler.SplitLine(line);
                DateTime date;
                int branchId;
                decimal amount;
                if (f.Count < 5
                    || !FileHandler.TryParseDate(f[0], out date)
                    || !FileHandler.TryParseInt(f[1], out branchId)
                    || !FileHandler.TryParseDecimal(f[4], out amount))
                {
                    skipped++;
                    continue;
                }
                expenses.Add(new Expense(branchId, date, f[2], f[3], amount));
            }
            FileHandler.WarnSkipped(FileName, skipped);
        }
    }
}
