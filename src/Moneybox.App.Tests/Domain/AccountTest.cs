using System;
using Moneybox.App.Domain;
using NUnit.Framework;

namespace Moneybox.App.Tests.Domain
{
    [TestFixture]
    public class AccountTest
    {
        [Test]
        public void ShouldUpdateAccountBalanceAfterWithdraw()
        {
            var account = new Account()
            {
                Balance = 2m
            };
            account.Withdraw(1m);
            Assert.That(account.Balance, Is.EqualTo(1m));
            Assert.That(account.Withdrawn, Is.EqualTo(1m));
        }
        
        [Test]
        public void ShouldUpdateAccountBalanceAfterDeposit()
        {
            var account = new Account()
            {
                Balance = 2m
            };
            account.Deposit(1m);
            Assert.That(account.Balance, Is.EqualTo(3m));
            Assert.That(account.PaidIn, Is.EqualTo(1m));
        }

        [Test]
        public void ShowIfBalanceWillBeNegative()
        {
            var account = new Account()
            {
                Balance = 1m
            };
            Assert.That(account.CanWithdraw(2m), Is.False);
        }
        
        [Test]
        public void ShowIfBalanceWillBeCloseToZero()
        {
            var account = new Account()
            {
                Balance = 2m
            };
            Assert.That(account.WillBalanceBeLowAfter(1m), Is.True);
        }
        
        [Test]
        public void CanWithdrawToZero()
        {
            var account = new Account()
            {
                Balance = 5m
            };
            account.Withdraw(5m);
            Assert.That(account.Balance, Is.EqualTo(0m));
        }
        
        [Test]
        public void CannotWithdrawIfBalanceGoesBelowZero()
        {
            var account = new Account()
            {
                Balance = 5m
            };
            Assert.Throws<InvalidOperationException>(() => account.Withdraw(6m));
        }
        
        [Test]
        public void ShowIfPaidInAmountTooHigh()
        {
            var account = new Account()
            {
                PaidIn = 3999m
            };
            Assert.That(account.CanDeposit(2m), Is.False);
        }
        
        [Test]
        public void ShowIfPaidInAmountApproachLimit()
        {
            var account = new Account()
            {
                PaidIn = 3900m
            };
            Assert.That(account.WillApproachPayInLimitAfter(1m), Is.True);
        }
        
        [Test]
        public void CannotDepositIfTooCloseToPayInLimit()
        {
            var account = new Account()
            {
                PaidIn = 3900m
            };
            Assert.Throws<InvalidOperationException>(() => account.Deposit(200m));
        }
    }
}