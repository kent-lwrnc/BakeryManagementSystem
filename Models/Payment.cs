using System;

namespace BakeryManagementSystem
{
    public abstract class Payment
    {
        protected decimal amount;

        public Payment(decimal amount)
        {
            this.amount = amount;
        }

        public decimal Amount { get { return amount; } }

        public abstract void Process();
    }

    public class Cash : Payment
    {
        private decimal cashTendered;

        public Cash(decimal amount, decimal cashTendered) : base(amount)
        {
            this.cashTendered = cashTendered;
        }

        public decimal CashTendered { get { return cashTendered; } }

        public override void Process()
        {
            if (cashTendered < amount)
            {
                throw new InvalidOperationException("The cash received is less than the amount due.");
            }
        }

        public decimal ComputeChange()
        {
            return cashTendered - amount;
        }
    }

    public class EWalletPayment : Payment
    {
        private string provider;
        private string referenceNo;

        public EWalletPayment(decimal amount, string provider, string referenceNo) : base(amount)
        {
            this.provider = provider;
            this.referenceNo = referenceNo;
        }

        public string Provider { get { return provider; } }
        public string ReferenceNo { get { return referenceNo; } }

        public override void Process()
        {
            if (referenceNo == null || referenceNo.Trim().Length < 4)
            {
                throw new InvalidOperationException("Please enter a valid reference number (at least 4 characters).");
            }
        }
    }
}
