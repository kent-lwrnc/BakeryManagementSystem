using System;
using System.Collections.Generic;

namespace BakeryManagementSystem
{
    public class InventoryManager
    {
        private const string FileName = "products.csv";
        private List<Product> products = new List<Product>();
        private int nextProductId = 1;

        public Product AddProduct(int branchId, string name, string category, decimal price, int stock, int lowStockLevel)//
        {
            Product p = new Product(nextProductId, branchId, name, category, price, stock, lowStockLevel);
            nextProductId++;
            products.Add(p);
            return p;
        }

        public void AddProduct(int branchId)
        {
            Console.WriteLine("--- Add Product ---");
            string name = Input.ReadString("Product name: ");
            string category = Input.ReadString("Category (e.g. Bread, Pastry, Cake): ");
            decimal price = Input.ReadDecimal("Price: ", 0.50m);
            int stock = Input.ReadInt("Starting stock quantity: ", 0, int.MaxValue);
            int low = Input.ReadInt("Low-stock level (warn when stock is at or below this): ", 0, int.MaxValue);
            Product p = AddProduct(branchId, name, category, price, stock, low);
            Console.WriteLine("Product added successfully. Product ID: " + p.ProductId);
        }

        public Product FindProduct(int id, int branchId)
        {
            foreach (Product p in products)
            {
                if (p.ProductId == id && p.BranchId == branchId)
                {
                    return p;
                }
            }
            return null;
        }

        private List<Product> GetBranchProducts(int branchId)
        {
            List<Product> list = new List<Product>();
            foreach (Product p in products)
            {
                if (p.BranchId == branchId)
                {
                    list.Add(p);
                }
            }
            return list;
        }

        public void EditProduct(int branchId)
        {
            Console.WriteLine("--- Edit Product ---");
            Product p = PickProduct(branchId);
            if (p == null)
            {
                return;
            }

            bool done = false;
            string notice = "";
            while (!done)
            {
                Input.ClearScreen();
                Console.WriteLine("--- Edit Product ---");
                if (notice.Length > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(notice);
                    Console.ResetColor();
                }
                Console.WriteLine();
                Console.WriteLine("Editing: " + p.Name + " (ID " + p.ProductId + ")");
                Console.WriteLine("1. Name           : " + p.Name);
                Console.WriteLine("2. Category       : " + p.Category);
                Console.WriteLine("3. Price          : " + Money.Format(p.Price));
                Console.WriteLine("4. Low-stock level: " + p.LowStockLevel);
                Console.WriteLine("0. Done");
                int choice = Input.ReadInt("What do you want to change? ", 0, 4);
                notice = "";
                switch (choice)
                {
                    case 1:
                        p.Name = Input.ReadString("New name: ");
                        notice = "Name updated.";
                        break;
                    case 2:
                        p.Category = Input.ReadString("New category: ");
                        notice = "Category updated.";
                        break;
                    case 3:
                        p.Price = Input.ReadDecimal("New price: ", 0.50m);
                        notice = "Price updated.";
                        break;
                    case 4:
                        p.LowStockLevel = Input.ReadInt("New low-stock level: ", 0, int.MaxValue);
                        notice = "Low-stock level updated.";
                        break;
                    case 0:
                        done = true;
                        break;
                }
            }
            Input.ClearScreen();
            Console.WriteLine("Product saved: " + p.Name + " (ID " + p.ProductId + ").");
        }

        public Product PickProduct(int branchId)
        {
            if (GetBranchProducts(branchId).Count == 0)
            {
                Console.WriteLine("There are no products in this branch yet.");
                return null;
            }
            ViewProducts(branchId);
            Console.WriteLine();
            string error = "";
            while (true)
            {
                int id = Input.ReadInt("Enter the product ID (0 to cancel): ", 0, int.MaxValue, error);
                if (id == 0)
                {
                    return null;
                }
                Product p = FindProduct(id, branchId);
                if (p != null)
                {
                    return p;
                }
                error = "ID not found.";
            }
        }

        public void DeleteProduct(int branchId)
        {
            Console.WriteLine("--- Delete Product ---");
            Product p = PickProduct(branchId);
            if (p == null)
            {
                return;
            }
            if (Input.ReadYesNo("Really delete \"" + p.Name + "\""))
            {
                products.Remove(p);
                Console.WriteLine("Product deleted.");
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }

        public void SetAvailability(int branchId)
        {
            Console.WriteLine("--- Set Availability ---");
            Product p = PickProduct(branchId);
            if (p == null)
            {
                return;
            }
            if (p.Stock == 0)
            {
                Console.WriteLine(p.Name + " is out of stock, so it stays Not available until it is restocked.");
                return;
            }
            bool status = Input.ReadYesNo("Should \"" + p.Name + "\" be available for sale");
            p.SetAvailability(status);
            Console.WriteLine(p.Name + " is now " + (status ? "available" : "NOT available") + " for sale.");
        }

        private void PrintProductTable(List<Product> list)
        {
            string[] headers = { "ID", "Name", "Category", "Price", "Stock", "Low level", "Status", "Alert" };
            bool[] right = { true, false, false, true, true, true, false, false };
            List<string[]> rows = new List<string[]>();
            foreach (Product p in list)
            {
                rows.Add(new string[] {
                    p.ProductId.ToString(),
                    Text.Fit(p.Name, 24),
                    Text.Fit(p.Category, 14),
                    p.Price.ToString("N2"),
                    p.Stock.ToString(),
                    p.LowStockLevel.ToString(),
                    p.IsAvailable ? "Available" : "Not available",
                    (p.Stock == 0) ? "OUT OF STOCK" : (p.IsLowStock() ? "LOW STOCK" : "") });
            }
            TableDisplay.Print(headers, rows, right);
        }

        public void ViewProducts(int branchId)
        {
            List<Product> list = GetBranchProducts(branchId);
            if (list.Count == 0)
            {
                Console.WriteLine("There are no products in this branch yet.");
                return;
            }
            PrintProductTable(list);
        }

        public void SearchProduct(int branchId, string keyword)
        {
            string lower = keyword.ToLower();
            List<Product> found = new List<Product>();
            foreach (Product p in GetBranchProducts(branchId))
            {
                if (p.Name.ToLower().Contains(lower) 
                    || p.Category.ToLower().Contains(lower) 
                    || p.ProductId.ToString() == keyword)
                {
                    found.Add(p);
                }
            }
            if (found.Count == 0)
            {
                Console.WriteLine("No product matched \"" + keyword + "\".");
                return;
            }
            PrintProductTable(found);
        }

        private static int CompareById(Product a, Product b)
        {
            return a.ProductId.CompareTo(b.ProductId);
        }

        private static int CompareByName(Product a, Product b)
        {
            return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        }

        private static int CompareByCategory(Product a, Product b)
        {
            int result = string.Compare(a.Category, b.Category, StringComparison.OrdinalIgnoreCase);
            if (result != 0)
            {
                return result;
            }
            return CompareByName(a, b);
        }

        private static int CompareByAvailability(Product a, Product b)
        {
            int result = b.CanBeSold().CompareTo(a.CanBeSold());
            if (result != 0)
            {
                return result;
            }
            return CompareByCategory(a, b);
        }

        private static int CompareByPrice(Product a, Product b)
        {
            int result = a.Price.CompareTo(b.Price);
            if (result != 0)
            {
                return result;
            }
            return CompareByName(a, b);
        }

        private static int CompareByStockPriority(Product a, Product b)
        {
            bool aLow = a.IsLowStock();
            bool bLow = b.IsLowStock();
            if (aLow != bLow)
            {
                return bLow.CompareTo(aLow);
            }
            if (aLow)
            {
                int result = a.Stock.CompareTo(b.Stock);
                if (result != 0)
                {
                    return result;
                }
                return CompareByName(a, b);
            }
            return CompareByCategory(a, b);
        }

        public void ViewInventory(int branchId)
        {
            List<Product> list = GetBranchProducts(branchId);
            if (list.Count == 0)
            {
                Console.WriteLine("There are no products in this branch yet.");
                return;
            }
            list.Sort(CompareByStockPriority);
            PrintProductTable(list);
        }

        public void ViewProductsSorted(int branchId)
        {
            List<Product> list = GetBranchProducts(branchId);
            if (list.Count == 0)
            {
                Console.WriteLine("There are no products in this branch yet.");
                return;
            }
            Console.WriteLine("Sort by:");
            Console.WriteLine("1. ID");
            Console.WriteLine("2. Name");
            Console.WriteLine("3. Category");
            Console.WriteLine("4. Availability (available first)");
            Console.WriteLine("5. Price (lowest first)");
            int choice = Input.ReadInt("Choose how to sort: ", 1, 5);
            switch (choice)
            {
                case 1: list.Sort(CompareById); break;
                case 2: list.Sort(CompareByName); break;
                case 3: list.Sort(CompareByCategory); break;
                case 4: list.Sort(CompareByAvailability); break;
                case 5: list.Sort(CompareByPrice); break;
            }
            Console.WriteLine();
            PrintProductTable(list);
        }

        public int RemoveBranchProducts(int branchId)
        {
            int removed = 0;
            for (int i = products.Count - 1; i >= 0; i--)
            {
                if (products[i].BranchId == branchId)
                {
                    products.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }

        public void ViewInventoryOfBranches(List<Branch> branches)
        {
            foreach (Branch b in branches)
            {
                Console.WriteLine("=== INVENTORY: " + b.Name + " ===");
                ViewInventory(b.BranchId);
                Console.WriteLine();
            }
        }

        public List<Product> GetLowStockProducts(int branchId)
        {
            List<Product> low = new List<Product>();
            foreach (Product p in GetBranchProducts(branchId))
            {
                if (p.IsLowStock())
                {
                    low.Add(p);
                }
            }
            return low;
        }

        public void ViewLowStock(int branchId)
        {
            List<Product> low = GetLowStockProducts(branchId);
            if (low.Count == 0)
            {
                Console.WriteLine("All products have enough stock.");
                return;
            }
            Console.WriteLine("The following products are low on stock:");
            PrintProductTable(low);
        }

        private void PrintCustomerTable(List<Product> matches)
        {
            if (matches.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }
            matches.Sort(CompareByAvailability);
            List<string[]> rows = new List<string[]>();
            foreach (Product p in matches)
            {
                rows.Add(new string[] {
                    Text.Fit(p.Name, 24),
                    Text.Fit(p.Category, 14),
                    p.Price.ToString("N2"),
                    p.CanBeSold() ? "Available" : "Not available" });
            }
            TableDisplay.Print(new string[] { "Product", "Category", "Price (PHP)", "Availability" }, rows,
                new bool[] { false, false, true, false });
        }

        public void ViewAvailableProducts(int branchId, string keyword)
        {
            string lower = keyword.Trim().ToLower();
            List<Product> matches = new List<Product>();
            foreach (Product p in GetBranchProducts(branchId))
            {
                if (lower.Length == 0 || p.Name.ToLower().Contains(lower) || p.Category.ToLower().Contains(lower))
                {
                    matches.Add(p);
                }
            }
            PrintCustomerTable(matches);
        }

        public List<string> GetCategories(int branchId)
        {
            List<string> categories = new List<string>();
            foreach (Product p in GetBranchProducts(branchId))
            {
                bool known = false;
                foreach (string c in categories)
                {
                    if (c.ToLower() == p.Category.ToLower())
                    {
                        known = true;
                        break;
                    }
                }
                if (!known)
                {
                    categories.Add(p.Category);
                }
            }
            categories.Sort();
            return categories;
        }

        public void BrowseByCategory(int branchId)
        {
            List<string> categories = GetCategories(branchId);
            if (categories.Count == 0)
            {
                Console.WriteLine("There are no products in this branch yet.");
                return;
            }
            Console.WriteLine("Categories:");
            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine("  " + (i + 1) + ". " + categories[i]);
            }
            int choice = Input.ReadInt("Choose a category (0 to cancel): ", 0, categories.Count);
            if (choice == 0)
            {
                return;
            }
            string category = categories[choice - 1];
            List<Product> matches = new List<Product>();
            foreach (Product p in GetBranchProducts(branchId))
            {
                if (p.Category.ToLower() == category.ToLower())
                {
                    matches.Add(p);
                }
            }
            Console.WriteLine();
            Console.WriteLine("--- " + category + " ---");
            PrintCustomerTable(matches);
        }

        public void Save()
        {
            List<string> lines = new List<string>();
            lines.Add(FileHandler.JoinFields("NEXTID", nextProductId.ToString()));
            foreach (Product p in products)
            {
                lines.Add(FileHandler.JoinFields(
                    p.ProductId.ToString(),
                    p.BranchId.ToString(),
                    p.Name,
                    p.Category,
                    FileHandler.FormatDecimal(p.Price),
                    p.Stock.ToString(),
                    p.LowStockLevel.ToString(),
                    p.IsAvailable ? "1" : "0"));
            }
            FileHandler.WriteLines(FileName, lines);
        }

        public void Load()
        {
            products.Clear();
            nextProductId = 1;
            int savedNextId = 1;
            int skipped = 0;
            foreach (string line in FileHandler.ReadLines(FileName))
            {
                List<string> f = FileHandler.SplitLine(line);
                if (f[0] == "NEXTID")
                {
                    int n;
                    if (f.Count >= 2 && FileHandler.TryParseInt(f[1], out n))
                    {
                        savedNextId = n;
                    }
                    continue;
                }
                int id;
                int branchId;
                decimal price;
                int stock;
                int low;
                if (f.Count < 8
                    || !FileHandler.TryParseInt(f[0], out id)
                    || !FileHandler.TryParseInt(f[1], out branchId)
                    || !FileHandler.TryParseDecimal(f[4], out price)
                    || !FileHandler.TryParseInt(f[5], out stock)
                    || !FileHandler.TryParseInt(f[6], out low))
                {
                    skipped++;
                    continue;
                }
                Product p = new Product(id, branchId, f[2], f[3], price, stock, low);
                p.SetAvailability(f[7] == "1");
                products.Add(p);
                if (id >= nextProductId)
                {
                    nextProductId = id + 1;
                }
            }
            if (savedNextId > nextProductId)
            {
                nextProductId = savedNextId;
            }
            FileHandler.WarnSkipped(FileName, skipped);
        }
    }
}
