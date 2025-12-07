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
public class TransferMoneyTest
{
    [SetUp]
    public void SetUp()
    {
        _accountRepository = new Mock<IAccountRepository>();
        _notificationService = new Mock<INotificationService>();
        _transfer = new TransferMoney(_accountRepository.Object, _notificationService.Object);
    }

    private Mock<IAccountRepository> _accountRepository;
    private Mock<INotificationService> _notificationService;
    private TransferMoney _transfer;

    [Test]
    public void ShouldTransferMoneyFromAccountToAccount()
    {
        var fromAccount = CreateFromAccount(balance: 100m);
        var toAccount = CreateToAccount(balance: 0m);
        SetupAccounts(fromAccount, toAccount);

        _transfer.Execute(fromAccount.Id, toAccount.Id, 100m);

        _accountRepository.Verify(r => r.GetAccountById(fromAccount.Id), Times.Once);
        _accountRepository.Verify(r => r.GetAccountById(toAccount.Id), Times.Once);

        _accountRepository.Verify(r =>
                r.Update(It.Is<Account>(a =>
                    a.Id == fromAccount.Id &&
                    a.Balance == 0m &&
                    a.Withdrawn == 100m)),
            Times.Once);

        _accountRepository.Verify(r =>
                r.Update(It.Is<Account>(a =>
                    a.Id == toAccount.Id &&
                    a.Balance == 100m &&
                    a.PaidIn == 100m)),
            Times.Once);
    }

    [Test]
    public void ShouldNotifyUserIfFundsAreLow()
    {
        var fromAccount = CreateFromAccount(balance: 550m);
        var toAccount = CreateToAccount(balance: 0m);
        SetupAccounts(fromAccount, toAccount);

        _transfer.Execute(fromAccount.Id, toAccount.Id, 100m);

        _notificationService.Verify(n =>
                n.NotifyFundsLow("fromEmail@mail.com"),
            Times.Once);
    }

    [Test]
    public void ShouldNotifyUserIfPaidInAmountClose()
    {
        var fromAccount = CreateFromAccount(balance: 1000m);
        var toAccount = CreateToAccount(balance: 3400m, paidIn: 3400);
        SetupAccounts(fromAccount, toAccount);

        _transfer.Execute(fromAccount.Id, toAccount.Id, 200m);

        _notificationService.Verify(n =>
                n.NotifyApproachingPayInLimit("toEmail@mail.com"),
            Times.Once);
    }

    [Test]
    public void ShouldNotAllowTransferIfMoneyTooLow()
    {
        var fromAccount = CreateFromAccount(balance: 50m);
        var toAccount = CreateToAccount(balance: 0m);
        SetupAccounts(fromAccount, toAccount);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            _transfer.Execute(fromAccount.Id, toAccount.Id, 100m)
        );
        Assert.That(exception.Message, Is.EqualTo("Insufficient funds to make transfer"));

        _accountRepository.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        _notificationService.VerifyNoOtherCalls();
    }

    [Test]
    public void ShouldNotAllowTransferIfPaidInAmountReached()
    {
        var fromAccount = CreateFromAccount(balance: 1000m);
        var toAccount = CreateToAccount(balance: 3900m, paidIn: 3900m);
        SetupAccounts(fromAccount, toAccount);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            _transfer.Execute(fromAccount.Id, toAccount.Id, 200m)
        );
        Assert.That(exception.Message, Is.EqualTo("Account pay in limit reached"));

        _accountRepository.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        _notificationService.VerifyNoOtherCalls();
    }
    
    private static Account CreateFromAccount(decimal balance, decimal paidIn = 0m) =>
        new()
        {
            Id = Guid.NewGuid(),
            Balance = balance,
            Withdrawn = 0m,
            PaidIn = paidIn,
            User = new User { Email = "fromEmail@mail.com" }
        };

    private static Account CreateToAccount(decimal balance, decimal paidIn = 0m) =>
        new()
        {
            Id = Guid.NewGuid(),
            Balance = balance,
            Withdrawn = 0m,
            PaidIn = paidIn,
            User = new User { Email = "toEmail@mail.com" }
        };
    
    private void SetupAccounts(Account from, Account to)
    {
        _accountRepository.Setup(r => r.GetAccountById(from.Id))
            .Returns(from);
        _accountRepository.Setup(r => r.GetAccountById(to.Id))
            .Returns(to);
    }
}