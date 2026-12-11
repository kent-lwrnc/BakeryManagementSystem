using System;
using System.Collections.Generic;
using System.IO;

namespace BakeryManagementSystem
{
    public class Cashier
    {
        private const string BakeryName = "BOY BENITO'S BAKERY";
        private const int ReceiptWidth = 44;
        private const string FileName = "sales.csv";

        private List<Order> orders = new List<Order>();
        private InventoryManager inventory;
        private int nextOrderId = 1;

        public Cashier(InventoryManager inventory)
        {
            this.inventory = inventory;
        }

        public Order CreateOrder(int branchId, string cashierUsername)
        {
            Order order = new Order(nextOrderId, branchId, DateTime.Now, cashierUsername);
            nextOrderId++;
            return order;
        }

        public Order CreateOrder(int branchId, string cashierUsername, DateTime date)//
        {
            Order order = new Order(nextOrderId, branchId, date, cashierUsername);
            nextOrderId++;
            return order;
        }

        public void RecordPastSale(Order order)//
        {
            order.Status = "Completed";
            orders.Add(order);
        }

        public bool AddItem(Order order, int productId, int qty, out string message)
        {
            Product p = inventory.FindProduct(productId, order.BranchId);
            if (p == null)
            {
                message = "Product ID not found in this branch.";
                return false;
            }
            if (!p.IsAvailable)
            {
                message = p.Name + " is not available for sale.";
                return false;
            }
            int alreadyInOrder = order.GetQuantityOf(productId);
            int remaining = p.Stock - alreadyInOrder;
            if (qty > remaining)
            {
                message = "Not enough stock. Only " + remaining + " more piece(s) of " + p.Name + " can be added.";
                return false;
            }
            order.AddItem(new OrderItem(p, qty));
            message = "Added " + qty + " x " + p.Name + ".";
            return true;
        }

        public bool ProcessPayment(Order order, Payment payment, out string message)
        {
            try
            {
                payment.Process();
            }
            catch (InvalidOperationException ex)
            {
                message = ex.Message;
                return false;
            }
            order.AddPayment(payment);
            if (order.IsFullyPaid())
            {
                CompleteOrder(order);
            }
            message = "Payment accepted.";
            return true;
        }

        private void CompleteOrder(Order order)
        {
            foreach (OrderItem item in order.Items)
            {
                item.Product.DeductStock(item.Quantity);
            }
            order.Status = "Completed";
            orders.Add(order);
        }

        public int GetRemainingStock(Order order, int productId, out string message)
        {
            Product p = inventory.FindProduct(productId, order.BranchId);
            if (p == null)
            {
                message = "Product ID not found in this branch.";
                return 0;
            }
            if (p.Stock == 0)
            {
                message = p.Name + " is out of stock.";
                return 0;
            }
            if (!p.IsAvailable)
            {
                message = p.Name + " is not available for sale.";
                return 0;
            }
            int remaining = p.Stock - order.GetQuantityOf(productId);
            if (remaining <= 0)
            {
                if (p.Stock == 0)
                {
                    message = p.Name + " is out of stock.";
                }
                else
                {
                    message = "All the " + p.Name + " is already in this order.";
                }
                return 0;
            }
            message = "";
            return remaining;
        }

        public void NewSale(User user, int branchId, string branchName)
        {
            Console.WriteLine("---------- NEW SALE (" + branchName + ") ----------");
            inventory.ViewProducts(branchId);
            Console.WriteLine();

            Order order = CreateOrder(branchId, user.Username);
            bool adding = true;
            string idError = "";
            while (adding)
            {
                int id = Input.ReadInt("Enter product ID (0 = finish order): ", 0, int.MaxValue, idError);
                idError = "";
                if (id == 0)
                {
                    adding = false;
                }
                else
                {
                    string message;
                    int remaining = GetRemainingStock(order, id, out message);
                    if (remaining <= 0)
                    {
                        idError = message;
                    }
                    else
                    {
                        int qty = Input.ReadInt("Quantity (1 to " + remaining + "): ", 1, remaining);
                        AddItem(order, id, qty, out message);
                        Console.WriteLine("  " + message + " Running total: " + Money.Format(order.ComputeTotal()));
                    }
                }
            }

            if (order.Items.Count == 0)
            {
                order.Status = "Cancelled";
                Console.WriteLine("No items were added. Sale cancelled.");
                Input.Pause();
                return;
            }

            decimal total = order.ComputeTotal();
            Console.WriteLine();
            Console.WriteLine("TOTAL AMOUNT DUE: " + Money.Format(total));
            Console.WriteLine("1. Cash");
            Console.WriteLine("2. E-wallet (GCash / Maya)");
            Console.WriteLine("0. Cancel sale");
            int method = Input.ReadInt("Payment method: ", 0, 2);

            string msg = "";
            if (method == 0)
            {
                order.Status = "Cancelled";
                Console.WriteLine("Sale cancelled.");
                Input.Pause();
                return;
            }
            else if (method == 1)
            {
                decimal tendered = Input.ReadDecimal("Cash received: ", total);
                ProcessPayment(order, new Cash(total, tendered), out msg);
            }
            else
            {
                Console.WriteLine("1. GCash");
                Console.WriteLine("2. Maya");
                int provider = Input.ReadInt("E-wallet: ", 1, 2);
                string providerName = (provider == 1) ? "GCash" : "Maya";
                string reference = "";
                string referenceError = "";
                while (reference.Length < 4)
                {
                    reference = Input.ReadString("Reference number (at least 4 characters): ", referenceError);
                    if (reference.Length < 4)
                    {
                        referenceError = "Too short.";
                    }
                }
                ProcessPayment(order, new EWalletPayment(total, providerName, reference), out msg);
            }

            if (order.Status == "Completed")
            {
                PrintReceipt(order, branchName);
                foreach (OrderItem item in order.Items)
                {
                    if (item.Product.IsLowStock())
                    {
                        Console.WriteLine("ALERT: " + item.Product.Name + " is low on stock (" + item.Product.Stock + " left).");
                    }
                }
                Console.WriteLine();
                if (Input.ReadYesNo("Save this receipt as a text file"))
                {
                    string path = SaveReceipt(order, branchName);
                    if (path != null)
                    {
                        Console.WriteLine("Receipt saved to: " + path);
                    }
                }
            }
            else
            {
                Console.WriteLine("The payment was not completed. " + msg);
            }
            Input.Pause();
        }

        private List<string> BuildReceipt(Order order, string branchName)
        {
            List<string> lines = new List<string>();
            string line = new string('=', ReceiptWidth);
            string dash = new string('-', ReceiptWidth);
            lines.Add(line);
            lines.Add(Text.Center(BakeryName, ReceiptWidth));
            lines.Add(Text.Center(branchName, ReceiptWidth));
            lines.Add(Text.Center("SALES RECEIPT", ReceiptWidth));
            lines.Add(line);
            lines.Add("Order No. : " + order.OrderId);
            lines.Add("Date      : " + order.Date.ToString("MMM dd, yyyy hh:mm tt"));
            lines.Add("Cashier   : " + order.CashierUsername);
            lines.Add(dash);
            lines.Add(string.Format("{0,-18} {1,3}   {2,8} {3,10}", "Item", "Qty", "Price", "Amount"));
            lines.Add(dash);
            foreach (OrderItem item in order.Items)
            {
                lines.Add(string.Format("{0,-18} {1,3} x {2,8} {3,10}",
                    Text.Fit(item.Product.Name, 18),
                    item.Quantity,
                    item.UnitPrice.ToString("N2"),
                    item.GetSubtotal().ToString("N2")));
            }
            lines.Add(dash);
            lines.Add(Text.Row("TOTAL", Money.Format(order.ComputeTotal()), ReceiptWidth));
            lines.Add(dash);
            foreach (Payment p in order.Payments)
            {
                Cash cash = p as Cash;
                if (cash != null)
                {
                    lines.Add(Text.Row("Cash payment", Money.Format(cash.Amount), ReceiptWidth));
                    lines.Add(Text.Row("  Cash received", Money.Format(cash.CashTendered), ReceiptWidth));
                    lines.Add(Text.Row("  Change", Money.Format(cash.ComputeChange()), ReceiptWidth));
                }
                EWalletPayment wallet = p as EWalletPayment;
                if (wallet != null)
                {
                    lines.Add(Text.Row("E-wallet (" + wallet.Provider + ")", Money.Format(wallet.Amount), ReceiptWidth));
                    lines.Add(Text.Row("  Reference no.", wallet.ReferenceNo, ReceiptWidth));
                }
            }
            lines.Add(line);
            lines.Add(Text.Center("Thank you! Please come again.", ReceiptWidth));
            lines.Add(line);
            return lines;
        }

        public void PrintReceipt(Order order, string branchName)
        {
            Console.WriteLine();
            foreach (string text in BuildReceipt(order, branchName))
            {
                Console.WriteLine(text);
            }
        }

        public string SaveReceipt(Order order, string branchName)
        {
            string fileName = Path.Combine("Receipts", "receipt_" + order.OrderId.ToString("0000") + ".txt");
            if (FileHandler.WriteLines(fileName, BuildReceipt(order, branchName)))
            {
                return FileHandler.GetPath(fileName);
            }
            return null;
        }

        public decimal GetTotalSales(DateTime date, int branchId)
        {
            decimal total = 0;
            foreach (Order o in orders)
            {
                if (o.Date.Date == date.Date && (branchId == 0 || o.BranchId == branchId))
                {
                    total += o.ComputeTotal();
                }
            }
            return total;
        }

        private bool BranchInList(int branchId, List<Branch> branches)
        {
            foreach (Branch b in branches)
            {
                if (b.BranchId == branchId)
                {
                    return true;
                }
            }
            return false;
        }

        private void PrintSalesReport(string title, DateTime start, DateTime endExclusive, List<Branch> branches)
        {
            Console.WriteLine();
            Console.WriteLine("=== " + title + " ===");
            string[] headers = { "Branch", "Sales", "Total sales", "Cash", "E-wallet" };
            bool[] right = { false, true, true, true, true };
            List<string[]> rows = new List<string[]>();
            int allCount = 0;
            decimal allTotal = 0;
            decimal allCash = 0;
            decimal allWallet = 0;
            foreach (Branch b in branches)
            {
                int count = 0;
                decimal total = 0;
                decimal cash = 0;
                decimal wallet = 0;
                foreach (Order o in orders)
                {
                    if (o.BranchId != b.BranchId || o.Date < start || o.Date >= endExclusive)
                    {
                        continue;
                    }
                    count++;
                    total += o.ComputeTotal();
                    foreach (Payment p in o.Payments)
                    {
                        Cash c = p as Cash;
                        if (c != null)
                        {
                            cash += c.Amount;
                        }
                        EWalletPayment w = p as EWalletPayment;
                        if (w != null)
                        {
                            wallet += w.Amount;
                        }
                    }
                }
                rows.Add(new string[] { Text.Fit(b.Name, 24), count.ToString(), total.ToString("N2"), cash.ToString("N2"), wallet.ToString("N2") });
                allCount += count;
                allTotal += total;
                allCash += cash;
                allWallet += wallet;
            }
            if (branches.Count > 1)
            {
                rows.Add(new string[] { "ALL BRANCHES", allCount.ToString(), allTotal.ToString("N2"), allCash.ToString("N2"), allWallet.ToString("N2") });
            }
            TableDisplay.Print(headers, rows, right);
        }

        public void GetDailySalesSummary(DateTime date, List<Branch> branches)
        {
            PrintSalesReport("DAILY SALES REPORT: " + date.ToString("MMMM dd, yyyy"), date.Date, date.Date.AddDays(1), branches);
        }

        public void GetMonthlySalesSummary(int year, int month, List<Branch> branches)
        {
            DateTime start = new DateTime(year, month, 1);
            PrintSalesReport("MONTHLY SALES REPORT: " + start.ToString("MMMM yyyy"), start, start.AddMonths(1), branches);
        }

        public void GetYearlySalesSummary(int year, List<Branch> branches)
        {
            DateTime start = new DateTime(year, 1, 1);
            PrintSalesReport("YEARLY SALES REPORT: " + year, start, start.AddYears(1), branches);

            Console.WriteLine("Sales by month:");
            List<string[]> rows = new List<string[]>();
            int yearCount = 0;
            decimal yearTotal = 0;
            for (int m = 1; m <= 12; m++)
            {
                DateTime monthStart = new DateTime(year, m, 1);
                DateTime monthEnd = monthStart.AddMonths(1);
                int count = 0;
                decimal total = 0;
                foreach (Order o in orders)
                {
                    if (!BranchInList(o.BranchId, branches) || o.Date < monthStart || o.Date >= monthEnd)
                    {
                        continue;
                    }
                    count++;
                    total += o.ComputeTotal();
                }
                yearCount += count;
                yearTotal += total;
                rows.Add(new string[] { monthStart.ToString("MMMM"), count.ToString(), total.ToString("N2") });
            }
            rows.Add(new string[] { "TOTAL FOR " + year, yearCount.ToString(), yearTotal.ToString("N2") });
            TableDisplay.Print(new string[] { "Month", "Sales", "Total sales" }, rows, new bool[] { false, true, true });
        }

        public bool HasSales(int branchId)
        {
            foreach (Order o in orders)
            {
                if (o.BranchId == branchId)
                {
                    return true;
                }
            }
            return false;
        }

        public DateTime GetFirstSaleDate()
        {
            DateTime first = DateTime.Today;
            foreach (Order o in orders)
            {
                if (o.Date.Date < first)
                {
                    first = o.Date.Date;
                }
            }
            return first;
        }

        public void ViewDailyReport(List<Branch> branches)
        {
            DateTime date = Input.ReadDate("Date (yyyy-mm-dd, press Enter for today): ", GetFirstSaleDate(), DateTime.Today);
            GetDailySalesSummary(date, branches);
        }

        public void ViewMonthlyReport(List<Branch> branches)
        {
            DateTime first = GetFirstSaleDate();
            DateTime today = DateTime.Today;
            int year = Input.ReadInt("Year (" + first.Year + " to " + today.Year + "): ", first.Year, today.Year);
            int minMonth = (year == first.Year) ? first.Month : 1;
            int maxMonth = (year == today.Year) ? today.Month : 12;
            int month = Input.ReadInt("Month (" + minMonth + " to " + maxMonth + "): ", minMonth, maxMonth);
            GetMonthlySalesSummary(year, month, branches);
        }

        public void ViewYearlyReport(List<Branch> branches)
        {
            DateTime first = GetFirstSaleDate();
            DateTime today = DateTime.Today;
            int year = Input.ReadInt("Year (" + first.Year + " to " + today.Year + "): ", first.Year, today.Year);
            GetYearlySalesSummary(year, branches);
        }

        public void Save()
        {
            List<string> lines = new List<string>();
            foreach (Order o in orders)
            {
                string id = o.OrderId.ToString();
                lines.Add(FileHandler.JoinFields("ORDER", id, o.BranchId.ToString(), FileHandler.FormatDate(o.Date), o.Status, o.CashierUsername));
                foreach (OrderItem item in o.Items)
                {
                    lines.Add(FileHandler.JoinFields("ITEM", id,
                        item.Product.ProductId.ToString(),
                        item.Product.Name,
                        item.Quantity.ToString(),
                        FileHandler.FormatDecimal(item.UnitPrice)));
                }
                foreach (Payment p in o.Payments)
                {
                    Cash cash = p as Cash;
                    if (cash != null)
                    {
                        lines.Add(FileHandler.JoinFields("CASH", id,
                            FileHandler.FormatDecimal(cash.Amount),
                            FileHandler.FormatDecimal(cash.CashTendered)));
                    }
                    EWalletPayment wallet = p as EWalletPayment;
                    if (wallet != null)
                    {
                        lines.Add(FileHandler.JoinFields("EWALLET", id,
                            FileHandler.FormatDecimal(wallet.Amount),
                            wallet.Provider,
                            wallet.ReferenceNo));
                    }
                }
            }
            FileHandler.WriteLines(FileName, lines);
        }

        public void Load()
        {
            orders.Clear();
            nextOrderId = 1;
            int skipped = 0;
            Order current = null;
            foreach (string line in FileHandler.ReadLines(FileName))
            {
                List<string> f = FileHandler.SplitLine(line);
                string type = f[0];
                bool ok = false;
                if (type == "ORDER" && f.Count >= 6)
                {
                    int id;
                    int branchId;
                    DateTime date;
                    if (FileHandler.TryParseInt(f[1], out id)
                        && FileHandler.TryParseInt(f[2], out branchId)
                        && FileHandler.TryParseDate(f[3], out date))
                    {
                        current = new Order(id, branchId, date, f[5]);
                        current.Status = f[4];
                        orders.Add(current);
                        if (id >= nextOrderId)
                        {
                            nextOrderId = id + 1;
                        }
                        ok = true;
                    }
                }
                else if (type == "ITEM" && f.Count >= 6 && current != null)
                {
                    int productId;
                    int qty;
                    decimal price;
                    if (FileHandler.TryParseInt(f[2], out productId)
                        && FileHandler.TryParseInt(f[4], out qty)
                        && FileHandler.TryParseDecimal(f[5], out price))
                    {
                        Product p = inventory.FindProduct(productId, current.BranchId);
                        if (p == null)
                        {
                            p = new Product(productId, current.BranchId, f[3], "", price, 0, 0);
                        }
                        current.AddItem(new OrderItem(p, qty, price));
                        ok = true;
                    }
                }
                else if (type == "CASH" && f.Count >= 4 && current != null)
                {
                    decimal cashAmount;
                    decimal tendered;
                    if (FileHandler.TryParseDecimal(f[2], out cashAmount) && FileHandler.TryParseDecimal(f[3], out tendered))
                    {
                        current.AddPayment(new Cash(cashAmount, tendered));
                        ok = true;
                    }
                }
                else if (type == "EWALLET" && f.Count >= 5 && current != null)
                {
                    decimal walletAmount;
                    if (FileHandler.TryParseDecimal(f[2], out walletAmount))
                    {
                        current.AddPayment(new EWalletPayment(walletAmount, f[3], f[4]));
                        ok = true;
                    }
                }
                if (!ok)
                {
                    skipped++;
                }
            }
            FileHandler.WarnSkipped(FileName, skipped);
        }
    }
}
