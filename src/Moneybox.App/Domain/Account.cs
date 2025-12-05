using System;

namespace Moneybox.App.Domain
{
    public class Account
    {
        private const decimal PayInLimit = 4000m;
        private const decimal AccountLowThreshold = 500m;
        private const decimal PayInLimitThreshold = 500m;

        public Guid Id { get; set; }

        public User User { get; set; }

        public decimal Balance { get; set; }

        public decimal Withdrawn { get; set; }

        public decimal PaidIn { get; set; }
        
        public bool CanWithdraw(decimal amount)
        {
            return Balance - amount >= 0m;
        }

        public bool WillBalanceBeLowAfter(decimal amount)
        {
            return (Balance - amount) < AccountLowThreshold;
        }

        public bool CanDeposit(decimal amount)
        {
            return PaidIn + amount <= PayInLimit;
        }

        public bool WillApproachPayInLimitAfter(decimal amount)
        {
            return PayInLimit - (PaidIn + amount) < PayInLimitThreshold;
        }
        
        public void Withdraw(decimal amount)
        {
            if (!CanWithdraw(amount))
                throw new InvalidOperationException("Insufficient funds");

            Balance -= amount;
            Withdrawn += amount;
        }

        public void Deposit(decimal amount)
        {
            if (!CanDeposit(amount))
                throw new InvalidOperationException("Pay-in limit exceeded");

            Balance += amount;
            PaidIn += amount;
        }
    }
}
