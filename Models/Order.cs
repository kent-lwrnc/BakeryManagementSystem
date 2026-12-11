using System;
using System.Collections.Generic;

namespace BakeryManagementSystem
{
    public class Order
    {
        private int orderId;
        private int branchId;
        private DateTime date;
        private string status;
        private string cashierUsername;
        private List<OrderItem> items = new List<OrderItem>();
        private List<Payment> payments = new List<Payment>();

        public Order(int orderId, int branchId, DateTime date, string cashierUsername)
        {
            this.orderId = orderId;
            this.branchId = branchId;
            this.date = date;
            this.cashierUsername = cashierUsername;
            this.status = "Open";
        }

        public int OrderId { get { return orderId; } }
        public int BranchId { get { return branchId; } }
        public DateTime Date { get { return date; } }
        public string CashierUsername { get { return cashierUsername; } }
        public string Status { get { return status; } set { status = value; } }
        public List<OrderItem> Items { get { return items; } }
        public List<Payment> Payments { get { return payments; } }

        public void AddItem(OrderItem item)
        {
            foreach (OrderItem existing in items)
            {
                if (existing.Product.ProductId == item.Product.ProductId)
                {
                    existing.AddQuantity(item.Quantity);
                    return;
                }
            }
            items.Add(item);
        }

        public int GetQuantityOf(int productId)
        {
            foreach (OrderItem existing in items)
            {
                if (existing.Product.ProductId == productId)
                {
                    return existing.Quantity;
                }
            }
            return 0;
        }

        public void AddPayment(Payment payment)
        {
            payments.Add(payment);
        }

        public decimal ComputeTotal()
        {
            decimal total = 0;
            foreach (OrderItem item in items)
            {
                total += item.GetSubtotal();
            }
            return total;
        }

        public decimal GetAmountPaid()
        {
            decimal paid = 0;
            foreach (Payment p in payments)
            {
                paid += p.Amount;
            }
            return paid;
        }

        public decimal ComputeChange()
        {
            decimal change = 0;
            foreach (Payment p in payments)
            {
                Cash cash = p as Cash;
                if (cash != null)
                {
                    change += cash.ComputeChange();
                }
            }
            return change;
        }

        public bool IsFullyPaid()
        {
            return items.Count > 0 && GetAmountPaid() >= ComputeTotal();
        }
    }
}
