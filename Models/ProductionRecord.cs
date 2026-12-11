using System;

namespace BakeryManagementSystem
{
    public class ProductionRecord
    {
        private Product product;
        private DateTime date;
        private int quantityProduced;
        private int quantityLeftover;

        public ProductionRecord(Product product, DateTime date)
        {
            this.product = product;
            this.date = date;
        }

        public ProductionRecord(Product product, DateTime date, int quantityProduced, int quantityLeftover)
        {
            this.product = product;
            this.date = date;
            this.quantityProduced = quantityProduced;
            this.quantityLeftover = quantityLeftover;
        }

        public Product Product { get { return product; } }
        public DateTime Date { get { return date; } }
        public int QuantityProduced { get { return quantityProduced; } }
        public int QuantityLeftover { get { return quantityLeftover; } }

        public void LogProduction(int qty)
        {
            if (qty <= 0)
            {
                return;
            }
            quantityProduced += qty;
            product.AddStock(qty);
        }

        public bool LogLeftovers(int qty)
        {
            if (qty <= 0)
            {
                return false;
            }
            if (!product.DeductStock(qty))
            {
                return false;
            }
            quantityLeftover += qty;
            return true;
        }

        public decimal GetWasteValue()
        {
            return quantityLeftover * product.Price;
        }
    }
}
