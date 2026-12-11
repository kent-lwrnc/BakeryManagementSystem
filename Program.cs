using System;
using System.Collections.Generic;

namespace BakeryManagementSystem
{
    class Program
    {
        static BakerySystem bakery = new BakerySystem();
        static BranchRegistry branchRegistry = bakery.Branches;
        static UserManager userManager = bakery.Users;
        static InventoryManager inventory = bakery.Inventory;
        static Cashier cashier = bakery.Cashier;
        static ProductionManager productionManager = bakery.Production;
        static ExpenseManager expenseManager = bakery.Expenses;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bakery.Start();

            bool running = true;
            while (running)
            {
                Input.ClearScreen();
                Console.WriteLine("==============================================");
                Console.WriteLine("        BAKERY MANAGEMENT SYSTEM");
                Console.WriteLine("==============================================");
                Console.WriteLine("  1. Log in (Admin / Branch Manager / Staff)");
                Console.WriteLine("  2. Browse products (Customer)");
                Console.WriteLine("  0. Exit");
                Console.WriteLine("==============================================");
                Console.WriteLine("  Data folder: " + FileHandler.DataFolder);
                int choice = Input.ReadInt("Choose an option: ", 0, 2);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1: StartSession(); break;
                    case 2: CustomerMenu(); break;
                    case 0: running = false; break;
                }
                bakery.SaveAll();
            }
            bakery.SaveAll();
            Console.WriteLine("All data has been saved. Thank you for using the Bakery Management System. Goodbye!");
        }

        static void StartSession()
        {
            Console.WriteLine("---------- LOG IN ----------");
            User user = userManager.Login();
            if (user == null)
            {
                Console.WriteLine("Too many wrong attempts. Returning to the main screen.");
                Input.Pause();
                return;
            }
            switch (user.Role)
            {
                case Role.Admin:
                    AdminMenu(user);
                    break;
                case Role.BranchManager:
                    ManagerMenu(user);
                    break;
                case Role.Staff:
                    StaffMenu(user);
                    break;
            }
        }
        
        static void AdminMenu(User admin)
        {
            bool logout = false;
            while (!logout)
            {
                Input.ClearScreen();
                Console.WriteLine("========== ADMIN (OWNER) ==========");
                Console.WriteLine("1. Manage a branch (products, inventory, POS, expenses, staff)");
                Console.WriteLine("2. Sales reports (all branches)");
                Console.WriteLine("3. View inventory of all branches");
                Console.WriteLine("4. Manage branches");
                Console.WriteLine("5. Manage user accounts");
                Console.WriteLine("0. Log out");
                int choice = Input.ReadInt("Choose an option: ", 0, 5);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        {
                            Branch b = branchRegistry.SelectBranch();
                            if (b != null)
                            {
                                BranchMenu(admin, b.BranchId, b.Name);
                            }
                        }
                        break;
                    case 2:
                        SalesReportMenu(branchRegistry.GetAll());
                        break;
                    case 3:
                        inventory.ViewInventoryOfBranches(branchRegistry.GetAll());
                        Input.Pause();
                        break;
                    case 4:
                        BranchAdminMenu();
                        break;
                    case 5:
                        UserAccountsMenu(admin, 0);
                        break;
                    case 0:
                        logout = true;
                        break;
                }
                bakery.SaveAll();
            }
        }

        static void BranchAdminMenu()
        {
            bool back = false;
            while (!back)
            {
                Input.ClearScreen();
                Console.WriteLine("---------- MANAGE BRANCHES ----------");
                Console.WriteLine("1. Add branch");
                Console.WriteLine("2. View branches");
                Console.WriteLine("3. Delete branch");
                Console.WriteLine("0. Back");
                int choice = Input.ReadInt("Choose an option: ", 0, 3);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        branchRegistry.AddBranch();
                        break;
                    case 2:
                        branchRegistry.ViewBranches();
                        break;
                    case 3:
                        bakery.DeleteBranch();
                        break; 
                    case 0:
                        back = true;
                        break;
                }
                if (choice != 0)
                {
                    Input.Pause();
                }
                bakery.SaveAll();
            }
        }

        static void ManagerMenu(User manager)
        {
            Branch b = branchRegistry.FindBranch(manager.BranchId);
            if (b == null)
            {
                Console.WriteLine("Your branch could not be found. Please contact the admin.");
                Input.Pause();
                return;
            }
            BranchMenu(manager, b.BranchId, b.Name);
        }

        static void BranchMenu(User user, int branchId, string branchName)
        {
            bool back = false;
            while (!back)
            {
                Input.ClearScreen();
                Console.WriteLine("========== " + branchName.ToUpper() + " ==========");
                Console.WriteLine("Logged in as: " + user.Username + " (" + user.RoleName() + ")");
                ShowLowStockAlert(branchId);
                Console.WriteLine("1. Product management");
                Console.WriteLine("2. Inventory (stock, production, leftovers)");
                Console.WriteLine("3. Point of Sale (new sale)");
                Console.WriteLine("4. Sales reports of this branch");
                Console.WriteLine("5. Expenses and profit");
                Console.WriteLine("6. Staff accounts of this branch");
                Console.WriteLine(user.Role == Role.Admin ? "0. Back to admin menu" : "0. Log out");
                int choice = Input.ReadInt("Choose an option: ", 0, 6);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        ProductMenu(branchId);
                        break;
                    case 2:
                        InventoryMenu(branchId);
                        break;
                    case 3:
                        cashier.NewSale(user, branchId, branchName);
                        break;
                    case 4:
                        SalesReportMenu(GetBranchList(branchId));
                        break;
                    case 5:
                        ExpenseMenu(branchId);
                        break;
                    case 6:
                        UserAccountsMenu(user, branchId);
                        break;
                    case 0:
                        back = true;
                        break;
                }
                bakery.SaveAll();
            }
        }

        static List<Branch> GetBranchList(int branchId)
        {
            List<Branch> list = new List<Branch>();
            Branch b = branchRegistry.FindBranch(branchId);
            if (b != null)
            {
                list.Add(b);
            }
            return list;
        }

        static void ShowLowStockAlert(int branchId)
        {
            int lowCount = inventory.GetLowStockProducts(branchId).Count;
            if (lowCount > 0)
            {
                Console.WriteLine("!! LOW STOCK ALERT: " + lowCount + " product(s) need restocking");
            }
        }

        static void StaffMenu(User staff)
        {
            Branch b = branchRegistry.FindBranch(staff.BranchId);
            if (b == null)
            {
                Console.WriteLine("Your branch could not be found. Please contact the admin.");
                Input.Pause();
                return;
            }
            bool logout = false;
            while (!logout)
            {
                Input.ClearScreen();
                Console.WriteLine("========== STAFF - " + b.Name.ToUpper() + " ==========");
                Console.WriteLine("Logged in as: " + staff.Username);
                ShowLowStockAlert(b.BranchId);
                Console.WriteLine("1. View products and stock");
                Console.WriteLine("2. Point of Sale (new sale)");
                Console.WriteLine("3. Inventory (stock, production, leftovers)");
                Console.WriteLine("0. Log out");
                int choice = Input.ReadInt("Choose an option: ", 0, 3);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        inventory.ViewInventory(b.BranchId);
                        Input.Pause();
                        break;
                    case 2:
                        cashier.NewSale(staff, b.BranchId, b.Name);
                        break;
                    case 3:
                        InventoryMenu(b.BranchId);
                        break;
                    case 0:
                        logout = true;
                        break;
                }
                bakery.SaveAll();
            }
        }

        static void CustomerMenu()
        {
            Input.ClearScreen();
            Console.WriteLine("---------- CUSTOMER: CHOOSE A BRANCH ----------");
            Branch b = branchRegistry.SelectBranch();
            if (b == null)
            {
                return;
            }
            bool back = false;
            while (!back)
            {
                Input.ClearScreen();
                Console.WriteLine("---------- " + b.Name.ToUpper() + " ----------");
                Console.WriteLine("1. View all products and availability");
                Console.WriteLine("2. Search by product name or category");
                Console.WriteLine("3. Browse by category");
                Console.WriteLine("4. Choose another branch");
                Console.WriteLine("0. Back");
                int choice = Input.ReadInt("Choose an option: ", 0, 4);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        inventory.ViewAvailableProducts(b.BranchId, "");
                        break;
                    case 2:
                        inventory.ViewAvailableProducts(b.BranchId, Input.ReadString("Enter a product name or category: "));
                        break;
                    case 3:
                        inventory.BrowseByCategory(b.BranchId);
                        break;
                    case 4:
                        {
                            Branch other = branchRegistry.SelectBranch();
                            if (other != null)
                            {
                                b = other;
                            }
                        }
                        break;
                    case 0:
                        back = true;
                        break;
                }
                if (choice >= 1 && choice <= 3)
                {
                    Input.Pause();
                }
            }
        }

        static void ProductMenu(int branchId)
        {
            bool back = false;
            while (!back)
            {
                Input.ClearScreen();
                Console.WriteLine("---------- PRODUCT MANAGEMENT ----------");
                Console.WriteLine("1. Add product");
                Console.WriteLine("2. Edit product");
                Console.WriteLine("3. Delete product");
                Console.WriteLine("4. View all products (choose the sorting)");
                Console.WriteLine("5. Search product (name, category, or ID)");
                Console.WriteLine("6. Set availability (for sale / not for sale)");
                Console.WriteLine("0. Back");
                int choice = Input.ReadInt("Choose an option: ", 0, 6);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        inventory.AddProduct(branchId);
                        break;
                    case 2:
                        inventory.EditProduct(branchId);
                        break;
                    case 3:
                        inventory.DeleteProduct(branchId);
                        break;
                    case 4:
                        inventory.ViewProductsSorted(branchId);
                        break;
                    case 5:
                        inventory.SearchProduct(branchId, Input.ReadString("Enter a product name, category, or ID: "));
                        break;
                    case 6:
                        inventory.SetAvailability(branchId);
                        break;
                    case 0:
                        back = true;
                        break;
                }
                if (choice != 0)
                {
                    Input.Pause();
                }
                bakery.SaveAll();
            }
        }

        static void InventoryMenu(int branchId)
        {
            bool back = false;
            while (!back)
            {
                Input.ClearScreen();
                Console.WriteLine("---------- INVENTORY ----------");
                Console.WriteLine("1. View inventory (stock levels)");
                Console.WriteLine("2. Log bread baked today (adds to stock)");
                Console.WriteLine("3. Log leftovers / unsold (removes from stock)");
                Console.WriteLine("4. View low-stock products");
                Console.WriteLine("5. Waste summary");
                Console.WriteLine("0. Back");
                int choice = Input.ReadInt("Choose an option: ", 0, 5);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        inventory.ViewProducts(branchId);
                        break;
                    case 2:
                        productionManager.LogProduction(branchId);
                        break;
                    case 3:
                        productionManager.LogLeftovers(branchId);
                        break;
                    case 4:
                        inventory.ViewLowStock(branchId);
                        break;
                    case 5:
                        productionManager.ViewWasteSummary(AskDate(), branchId);
                        break;
                    case 0:
                        back = true;
                        break;
                }
                if (choice != 0)
                {
                    Input.Pause();
                }
                bakery.SaveAll();
            }
        }

        static DateTime AskDate()
        {
            return Input.ReadDate("Date (yyyy-mm-dd, press Enter for today): ", cashier.GetFirstSaleDate(), DateTime.Today);
        }

        static void SalesReportMenu(List<Branch> branches)
        {
            bool back = false;
            while (!back)
            {
                Input.ClearScreen();
                Console.WriteLine("---------- SALES REPORTS ----------");
                Console.WriteLine("1. Daily report");
                Console.WriteLine("2. Monthly report");
                Console.WriteLine("3. Yearly report");
                Console.WriteLine("0. Back");
                int choice = Input.ReadInt("Choose an option: ", 0, 3);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        cashier.ViewDailyReport(branches);
                        break;
                    case 2:
                        cashier.ViewMonthlyReport(branches);
                        break;
                    case 3:
                        cashier.ViewYearlyReport(branches);
                        break;
                    case 0:
                        back = true;
                        break;
                }
                if (choice != 0)
                {
                    Input.Pause();
                }
            }
        }

        static void ExpenseMenu(int branchId)
        {
            bool back = false;
            while (!back)
            {
                Input.ClearScreen();
                Console.WriteLine("------- EXPENSES AND PROFIT -------");
                Console.WriteLine("1. Add expense");
                Console.WriteLine("2. View expenses of a day");
                Console.WriteLine("3. Daily profit estimate");
                Console.WriteLine("0. Back");
                int choice = Input.ReadInt("Choose an option: ", 0, 3);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        expenseManager.AddExpense(branchId);
                        break;
                    case 2:
                        expenseManager.ViewExpenses(AskDate(), branchId);
                        break;
                    case 3:
                        {
                            DateTime date = AskDate();
                            expenseManager.ViewDailyProfit(date, branchId, cashier.GetTotalSales(date, branchId));
                        }
                        break;
                    case 0:
                        back = true;
                        break;
                }
                if (choice != 0)
                {
                    Input.Pause();
                }
                bakery.SaveAll();
            }
        }

        static void UserAccountsMenu(User current, int branchId)
        {
            bool back = false;
            while (!back)
            {
                Input.ClearScreen();
                Console.WriteLine("---------- USER ACCOUNTS ----------");
                Console.WriteLine("1. Add account");
                Console.WriteLine("2. Remove account");
                Console.WriteLine("3. View accounts");
                Console.WriteLine("0. Back");
                int choice = Input.ReadInt("Choose an option: ", 0, 3);
                Input.ClearScreen();
                switch (choice)
                {
                    case 1:
                        userManager.AddAccount(current, branchId, branchRegistry);
                        break;
                    case 2:
                        userManager.RemoveAccount(current, branchId, branchRegistry);
                        break;
                    case 3:
                        userManager.ViewUsers(branchId, branchRegistry);
                        break;
                    case 0:
                        back = true;
                        break;
                }
                if (choice != 0)
                {
                    Input.Pause();
                }
                bakery.SaveAll();
            }
        }
    }
}
