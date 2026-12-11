using System;
using System.Collections.Generic;

namespace BakeryManagementSystem
{
    public class BakerySystem
    {
        private BranchRegistry branches = new BranchRegistry();
        private UserManager users = new UserManager();
        private InventoryManager inventory;
        private Cashier cashier;
        private ProductionManager production;
        private ExpenseManager expenses = new ExpenseManager();

        public BakerySystem()
        {
            inventory = new InventoryManager();
            cashier = new Cashier(inventory);
            production = new ProductionManager(inventory);
        }

        public BranchRegistry Branches { get { return branches; } }
        public UserManager Users { get { return users; } }
        public InventoryManager Inventory { get { return inventory; } }
        public Cashier Cashier { get { return cashier; } }
        public ProductionManager Production { get { return production; } }
        public ExpenseManager Expenses { get { return expenses; } }

        public void Start()//
        {
            if (!FileHandler.FileExists("branches.csv"))
            {
                SeedSampleData();
                SaveAll();
            }
            else
            {
                LoadAll();
                ShowWarnings();
                if (!users.HasUsers())
                {
                    string msg;
                    users.AddUser("admin", "admin123", Role.Admin, 0, out msg);
                    Console.WriteLine("No accounts were found, so the default admin account (admin / admin123) was created.");
                }
            }
        }

        public void LoadAll()
        {
            branches.Load();
            users.Load();
            inventory.Load();
            cashier.Load();
            production.Load();
            expenses.Load();
        }

        public void SaveAll()
        {
            branches.Save();
            users.Save();
            inventory.Save();
            cashier.Save();
            production.Save();
            expenses.Save();
            ShowWarnings();
        }

        public void ShowWarnings()
        {
            if (FileHandler.Warnings.Count == 0)
            {
                return;
            }
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (string warning in FileHandler.Warnings)
            {
                Console.WriteLine(warning);
            }
            Console.ResetColor();
            FileHandler.Warnings.Clear();
            Input.Pause();
        }

        public void DeleteBranch()
        {
            Console.WriteLine("--- Delete Branch ---");
            Branch b = branches.SelectBranch();
            if (b == null)
            {
                return;
            }
            if (cashier.HasSales(b.BranchId))
            {
                Console.WriteLine(b.Name + "has sales history, so it cannot be deleted. The reports need that history.");
                return;
            }
            Console.WriteLine("Deleting " + b.Name + " will also delete its products, its managers and staff accounts, and its expenses.");
            if (!Input.ReadYesNo("Really delete \"" + b.Name + "\""))
            {
                Console.WriteLine("Cancelled.");
                return;
            }
            int productCount = inventory.RemoveBranchProducts(b.BranchId);
            int accountCount = users.RemoveBranchUsers(b.BranchId);
            int expenseCount = expenses.RemoveBranchExpenses(b.BranchId);
            production.RemoveBranchRecords(b.BranchId);
            branches.RemoveBranch(b);
            Console.WriteLine(b.Name + " was deleted (" + productCount + " products, " + accountCount + " acounts, and " + expenseCount + " expenses removed).");
        }

        private void SeedSampleData()//
        {
            Branch main = branches.AddBranch("Main Branch");
            Branch second = branches.AddBranch("Second Branch");

            string msg;
            users.AddUser("admin", "admin123", Role.Admin, 0, out msg);
            users.AddUser("manager1", "manager123", Role.BranchManager, main.BranchId, out msg);
            users.AddUser("staff1", "staff123", Role.Staff, main.BranchId, out msg);
            users.AddUser("manager2", "manager123", Role.BranchManager, second.BranchId, out msg);
            users.AddUser("staff2", "staff123", Role.Staff, second.BranchId, out msg);
            List<Product> mainProducts = new List<Product>();
            AddSeedProduct(mainProducts, main.BranchId, "Pandesal", "Bread", 4.00m, 150, 30);
            AddSeedProduct(mainProducts, main.BranchId, "Spanish Bread", "Bread", 10.00m, 60, 15);
            AddSeedProduct(mainProducts, main.BranchId, "Monay", "Bread", 8.00m, 50, 15);
            AddSeedProduct(mainProducts, main.BranchId, "Pan de Coco", "Bread", 10.00m, 40, 10);
            AddSeedProduct(mainProducts, main.BranchId, "Hotdog Bun", "Bread", 12.00m, 40, 10);
            AddSeedProduct(mainProducts, main.BranchId, "Cheese Bread", "Bread", 12.00m, 35, 10);
            AddSeedProduct(mainProducts, main.BranchId, "Wheat Loaf", "Bread", 70.00m, 12, 4);
            AddSeedProduct(mainProducts, main.BranchId, "Loaf Bread", "Bread", 65.00m, 15, 4);
            AddSeedProduct(mainProducts, main.BranchId, "Ensaymada", "Pastry", 25.00m, 30, 8);
            AddSeedProduct(mainProducts, main.BranchId, "Cheese Roll", "Pastry", 12.00m, 40, 10);
            AddSeedProduct(mainProducts, main.BranchId, "Egg Pie Slice", "Pastry", 30.00m, 8, 10);   
            AddSeedProduct(mainProducts, main.BranchId, "Buko Pie Slice", "Pastry", 35.00m, 16, 6);
            AddSeedProduct(mainProducts, main.BranchId, "Empanada", "Pastry", 25.00m, 24, 8);
            Product hopia = inventory.AddProduct(main.BranchId, "Hopia", "Pastry", 15.00m, 30, 10);
            hopia.SetAvailability(false);                                                            
            mainProducts.Add(hopia);
            AddSeedProduct(mainProducts, main.BranchId, "Brownies", "Pastry", 20.00m, 0, 5);          
            AddSeedProduct(mainProducts, main.BranchId, "Cookies Pack", "Pastry", 40.00m, 20, 6);
            AddSeedProduct(mainProducts, main.BranchId, "Mamon", "Cake", 15.00m, 40, 10);
            AddSeedProduct(mainProducts, main.BranchId, "Mocha Roll Slice", "Cake", 35.00m, 18, 6);
            AddSeedProduct(mainProducts, main.BranchId, "Chiffon Cake Slice", "Cake", 40.00m, 18, 6);
            AddSeedProduct(mainProducts, main.BranchId, "Chocolate Cake Slice", "Cake", 55.00m, 20, 6);
            AddSeedProduct(mainProducts, main.BranchId, "Ube Cake Slice", "Cake", 60.00m, 16, 6);
            AddSeedProduct(mainProducts, main.BranchId, "Chocolate Cake (Whole)", "Cake", 550.00m, 4, 2);
            AddSeedProduct(mainProducts, main.BranchId, "Cupcake", "Cake", 30.00m, 24, 8);
            List<Product> secondProducts = new List<Product>();
            AddSeedProduct(secondProducts, second.BranchId, "Pandesal", "Bread", 4.50m, 120, 30);
            AddSeedProduct(secondProducts, second.BranchId, "Spanish Bread", "Bread", 10.00m, 40, 12);
            AddSeedProduct(secondProducts, second.BranchId, "Monay", "Bread", 8.00m, 35, 10);
            AddSeedProduct(secondProducts, second.BranchId, "Pan de Coco", "Bread", 10.00m, 30, 10);
            AddSeedProduct(secondProducts, second.BranchId, "Loaf Bread", "Bread", 65.00m, 10, 3);
            AddSeedProduct(secondProducts, second.BranchId, "Ensaymada", "Pastry", 28.00m, 20, 6);
            AddSeedProduct(secondProducts, second.BranchId, "Cheese Roll", "Pastry", 12.00m, 25, 8);
            AddSeedProduct(secondProducts, second.BranchId, "Egg Pie Slice", "Pastry", 30.00m, 14, 5);
            AddSeedProduct(secondProducts, second.BranchId, "Mamon", "Cake", 15.00m, 30, 10);
            AddSeedProduct(secondProducts, second.BranchId, "Chocolate Cake Slice", "Cake", 55.00m, 15, 5);
            AddSeedProduct(secondProducts, second.BranchId, "Cupcake", "Cake", 30.00m, 20, 6);

            Console.WriteLine("Creating 3 years of demo sales and expenses. Please wait...");
            Random rng = new Random(2026); 
            SeedHistory(main.BranchId, "staff1", mainProducts, rng);
            SeedHistory(second.BranchId, "staff2", secondProducts, rng);
        }

        private void AddSeedProduct(List<Product> list, int branchId, string name, string category, decimal price, int stock, int low)
        {
            list.Add(inventory.AddProduct(branchId, name, category, price, stock, low));
        }

        private void SeedHistory(int branchId, string staffName, List<Product> products, Random rng)
        {
            DateTime start = DateTime.Today.AddYears(-3);
            for (DateTime day = start; day < DateTime.Today; day = day.AddDays(1))
            {
                int salesToday = rng.Next(3, 8);
                for (int i = 0; i < salesToday; i++)
                {
                    DateTime when = day.AddHours(7 + rng.Next(0, 11)).AddMinutes(rng.Next(0, 60));
                    Order order = cashier.CreateOrder(branchId, staffName, when);
                    int itemCount = rng.Next(1, 4);
                    for (int k = 0; k < itemCount; k++)
                    {
                        Product p = products[rng.Next(products.Count)];
                        int qty;
                        if (p.Price < 15m) { qty = rng.Next(5, 31); }
                        else if (p.Price < 100m) { qty = rng.Next(1, 5); }
                        else { qty = rng.Next(1, 3); }
                        order.AddItem(new OrderItem(p, qty));
                    }
                    decimal total = order.ComputeTotal();
                    if (rng.Next(0, 4) == 0)
                    {
                        order.AddPayment(new EWalletPayment(total, "GCash", "REF" + rng.Next(100000, 999999)));
                    }
                    else
                    {
                        order.AddPayment(new Cash(total, total));
                    }
                    cashier.RecordPastSale(order);
                }

                if (day.DayOfWeek == DayOfWeek.Monday)
                {
                    expenses.AddExpense(branchId, day, "Flour, sugar and other ingredients", "Ingredients", rng.Next(30, 51) * 100);
                }
                if (day.Day == 1)
                {
                    expenses.AddExpense(branchId, day, "Electricity bill", "Utilities", rng.Next(30, 51) * 100);
                }
                if (day.Day == 5)
                {
                    expenses.AddExpense(branchId, day, "Packaging and supplies", "Supplies", rng.Next(8, 21) * 100);
                }
                if (day.Day == 15)
                {
                    expenses.AddExpense(branchId, day, "Water bill", "Utilities", rng.Next(5, 13) * 100);
                }
            }
        }
    }
}
