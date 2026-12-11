using System;

namespace BakeryManagementSystem
{
    public class Product
    {
        private int productId;
        private int branchId;
        private string name;
        private string category;
        private decimal price;
        private int stock;
        private int lowStockLevel;
        private bool isAvailable;

        public Product(int productId, int branchId, string name, string category, decimal price, int stock, int lowStockLevel)
        {
            this.productId = productId;
            this.branchId = branchId;
            this.name = name;
            this.category = category;
            this.price = price;
            this.stock = stock;
            this.lowStockLevel = lowStockLevel;
            this.isAvailable = true;
        }

        public int ProductId { get { return productId; } }
        public int BranchId { get { return branchId; } }
        public string Name { get { return name; } set { name = value; } }
        public string Category { get { return category; } set { category = value; } }
        public decimal Price { get { return price; } set { price = value; } }
        public int Stock { get { return stock; } }
        public int LowStockLevel { get { return lowStockLevel; } set { lowStockLevel = value; } }
        public bool IsAvailable { get { return isAvailable; } }

        public bool IsLowStock()
        {
            return stock <= lowStockLevel;
        }

        public bool CanBeSold()
        {
            return isAvailable && stock > 0;
        }

        public bool DeductStock(int qty)
        {
            if (qty <= 0 || qty > stock)
            {
                return false;
            }
            stock -= qty;
            if (stock == 0)
            {
                isAvailable = false;
            }
            return true;
        }

        public void AddStock(int qty)
        {
            if (qty > 0)
            {
                bool wasEmpty = (stock == 0);
                stock += qty;
                if (wasEmpty)
                {
                    isAvailable = true;
                }
            }
        }

        public bool SetAvailability(bool status)
        {
            if (status && stock <= 0)
            {
                return false;
            }
            isAvailable = status;
            return true;
        }
    }
}
