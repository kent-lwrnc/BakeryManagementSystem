using System;
using System.Collections.Generic;

namespace BakeryManagementSystem
{
    public class ProductionManager
    {
        private const string FileName = "production.csv";
        private List<ProductionRecord> records = new List<ProductionRecord>();
        private InventoryManager inventory;

        public ProductionManager(InventoryManager inventory)
        {
            this.inventory = inventory;
        }

        public void LogProduction(int branchId)
        {
            Console.WriteLine("--- Log Bread Baked Today ---");
            Product p = inventory.PickProduct(branchId);
            if (p == null)
            {
                return;
            }
            int qty = Input.ReadInt("How many " + p.Name + " were baked? ", 1, int.MaxValue);
            GetTodayRecord(p).LogProduction(qty);
            Console.WriteLine("Logged. " + p.Name + " stock is now " + p.Stock + ".");
        }

        public void LogLeftovers(int branchId)
        {
            Console.WriteLine("--- Log Leftovers ---");
            Product p = inventory.PickProduct(branchId);
            if (p == null)
            {
                return;
            }
            if (p.Stock == 0)
            {
                Console.WriteLine(p.Name + " has no stock, so there is nothing to log.");
                return;
            }
            int qty = Input.ReadInt("How many " + p.Name + " were left unsold? (1 to " + p.Stock + "): ", 1, p.Stock);
            GetTodayRecord(p).LogLeftovers(qty);
            Console.WriteLine("Logged. " + p.Name + " stock is now " + p.Stock + ".");
        }

        public ProductionRecord GetTodayRecord(Product p)
        {
            foreach (ProductionRecord r in records)
            {
                if (r.Product.ProductId == p.ProductId && r.Date.Date == DateTime.Today)
                {
                    return r;
                }
            }
            ProductionRecord created = new ProductionRecord(p, DateTime.Today);
            records.Add(created);
            return created;
        }

        public int RemoveBranchRecords(int branchId)
        {
            int removed = 0;
            for (int i = records.Count - 1; i >= 0; i--)
            {
                if (records[i].Product.BranchId == branchId)
                {
                    records.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }

        public void ViewWasteSummary(DateTime date, int branchId)
        {
            Console.WriteLine("--- Production and Waste on " + date.ToString("MMMM dd, yyyy") + " ---");
            List<string[]> rows = new List<string[]>();
            int totalProduced = 0;
            int totalLeft = 0;
            decimal totalWaste = 0;
            foreach (ProductionRecord r in records)
            {
                if (r.Date.Date != date.Date || r.Product.BranchId != branchId)
                {
                    continue;
                }
                totalProduced += r.QuantityProduced;
                totalLeft += r.QuantityLeftover;
                totalWaste += r.GetWasteValue();
                rows.Add(new string[] {
                    Text.Fit(r.Product.Name, 24),
                    r.QuantityProduced.ToString(),
                    r.QuantityLeftover.ToString(),
                    r.GetWasteValue().ToString("N2") });
            }
            if (rows.Count == 0)
            {
                Console.WriteLine("No production or leftovers were logged on this date.");
                return;
            }
            rows.Add(new string[] { "TOTAL", totalProduced.ToString(), totalLeft.ToString(), totalWaste.ToString("N2") });
            TableDisplay.Print(new string[] { "Product", "Baked", "Leftover", "Waste value" }, rows,
                new bool[] { false, true, true, true });
        }

        public void Save()
        {
            List<string> lines = new List<string>();
            foreach (ProductionRecord r in records)
            {
                lines.Add(FileHandler.JoinFields(
                    FileHandler.FormatDate(r.Date),
                    r.Product.ProductId.ToString(),
                    r.Product.BranchId.ToString(),
                    r.Product.Name,
                    FileHandler.FormatDecimal(r.Product.Price),
                    r.QuantityProduced.ToString(),
                    r.QuantityLeftover.ToString()));
            }
            FileHandler.WriteLines(FileName, lines);
        }

        public void Load()
        {
            records.Clear();
            int skipped = 0;
            foreach (string line in FileHandler.ReadLines(FileName))
            {
                List<string> f = FileHandler.SplitLine(line);
                DateTime date;
                int productId;
                int branchId;
                decimal price;
                int produced;
                int leftover;
                if (f.Count < 7
                    || !FileHandler.TryParseDate(f[0], out date)
                    || !FileHandler.TryParseInt(f[1], out productId)
                    || !FileHandler.TryParseInt(f[2], out branchId)
                    || !FileHandler.TryParseDecimal(f[4], out price)
                    || !FileHandler.TryParseInt(f[5], out produced)
                    || !FileHandler.TryParseInt(f[6], out leftover))
                {
                    skipped++;
                    continue;
                }
                Product p = inventory.FindProduct(productId, branchId);
                if (p == null)
                {
                    p = new Product(productId, branchId, f[3], "", price, 0, 0);
                }
                records.Add(new ProductionRecord(p, date, produced, leftover));
            }
            FileHandler.WarnSkipped(FileName, skipped);
        }
    }
}
