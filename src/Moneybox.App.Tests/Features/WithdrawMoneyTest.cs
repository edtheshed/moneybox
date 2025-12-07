using System;
using Moneybox.App.DataAccess;
using Moneybox.App.Domain;
using Moneybox.App.Domain.Services;
using Moneybox.App.Features;
using Moq;
using NUnit.Framework;

namespace Moneybox.App.Tests.Features;

[TestFixture]
[TestOf(typeof(TransferMoney))]
public class WithdrawMoneyTest
{
    [SetUp]
    public void SetUp()
    {
        _accountRepository = new Mock<IAccountRepository>();
        _notificationService = new Mock<INotificationService>();
        _withdraw = new WithdrawMoney(_accountRepository.Object, _notificationService.Object);
    }

    private Mock<IAccountRepository> _accountRepository;
    private Mock<INotificationService> _notificationService;
    private WithdrawMoney _withdraw;
    
    [Test]
    public void ShouldWithdrawMoneyFromAccount()
    {
        var account = CreateAccount(100m);

        _accountRepository.Setup(r => r.GetAccountById(account.Id))
            .Returns(account);

        _withdraw.Execute(account.Id, 100m);

        _accountRepository.Verify(r => r.GetAccountById(account.Id), Times.Once);

        _accountRepository.Verify(r =>
                r.Update(It.Is<Account>(a =>
                    a.Id == account.Id &&
                    a.Balance == 0m &&
                    a.Withdrawn == 100m)),
            Times.Once);
    }

    [Test]
    public void ShouldNotifyUserIfFundsAreLow()
    {
        var account = CreateAccount(550m);

        _accountRepository.Setup(r => r.GetAccountById(account.Id))
            .Returns(account);

        _withdraw.Execute(account.Id, 100m);

        _notificationService.Verify(n =>
                n.NotifyFundsLow("email@mail.com"),
            Times.Once);
    }

    [Test]
    public void ShouldNotAllowWithdrawIfMoneyTooLow()
    {
        var account = CreateAccount(50m);

        _accountRepository.Setup(r => r.GetAccountById(account.Id))
            .Returns(account);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            _withdraw.Execute(account.Id, 100m)
        );
        Assert.That(exception.Message, Is.EqualTo("Insufficient funds to make withdrawal"));

        _accountRepository.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        _notificationService.VerifyNoOtherCalls();
    }
    
    private static Account CreateAccount(decimal balance, decimal paidIn = 0m) =>
        new()
        {
            Id = Guid.NewGuid(),
            Balance = balance,
            Withdrawn = 0m,
            PaidIn = paidIn,
            User = new User { Email = "email@mail.com" }
        };
}