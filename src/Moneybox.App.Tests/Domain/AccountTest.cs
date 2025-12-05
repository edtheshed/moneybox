using System;
using Moneybox.App;
using NUnit.Framework;

namespace Moneybox.App.Tests.Domain
{
    [TestFixture]
    public class AccountTest
    {

        [Test]
        public void CannotWithdrawIfBalanceIsZero()
        {
            var account = new Account()
            {
                Balance = 0
            };
            Assert.Throws<InvalidOperationException>(() => account.Transfer(1));
        }
    }
}