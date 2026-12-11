using System;

namespace BakeryManagementSystem
{
    public class OrderItem
    {
        private Product product;
        private int quantity;
        private decimal unitPrice;

        public OrderItem(Product product, int quantity)
        {
            this.product = product;
            this.quantity = quantity;
            this.unitPrice = product.Price; 
        }

        public OrderItem(Product product, int quantity, decimal unitPrice)
        {
            this.product = product;
            this.quantity = quantity;
            this.unitPrice = unitPrice;
        }

        public Product Product { get { return product; } }
        public int Quantity { get { return quantity; } }
        public decimal UnitPrice { get { return unitPrice; } }

        public void AddQuantity(int qty)
        {
            quantity += qty;
        }

        public decimal GetSubtotal()
        {
            return unitPrice * quantity;
        }
    }
}
