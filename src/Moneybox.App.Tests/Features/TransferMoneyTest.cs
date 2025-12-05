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
    private Mock<IAccountRepository> _accountRepository;
    private Mock<INotificationService> _notificationService;
    private TransferMoney _transfer;

    private readonly Guid _fromAccountId = Guid.NewGuid();
    private readonly Guid _toAccountId = Guid.NewGuid();

    [SetUp]
    public void SetUp()
    {
        _accountRepository = new Mock<IAccountRepository>();
        _notificationService = new Mock<INotificationService>();
        _transfer = new TransferMoney(_accountRepository.Object, _notificationService.Object);
    }

    [Test]
    public void ShouldTransferMoneyFromAccountToAccount()
    {
        var fromAccount = new Account
        {
            Id = _fromAccountId,
            Balance = 100m,
            Withdrawn = 0m,
            PaidIn = 0m,
            User = new User { Email = "fromEmail@mail.com" }
        };

        var toAccount = new Account
        {
            Id = _toAccountId,
            Balance = 0m,
            Withdrawn = 0m,
            PaidIn = 0m,
            User = new User { Email = "toEmail@mail.com" }
        };

        _accountRepository.Setup(r => r.GetAccountById(_fromAccountId))
            .Returns(fromAccount);
        _accountRepository.Setup(r => r.GetAccountById(_toAccountId))
            .Returns(toAccount);

        _transfer.Execute(_fromAccountId, _toAccountId, 100m);

        _accountRepository.Verify(r => r.GetAccountById(_fromAccountId), Times.Once);
        _accountRepository.Verify(r => r.GetAccountById(_toAccountId), Times.Once);

        _accountRepository.Verify(r =>
                r.Update(It.Is<Account>(a =>
                    a.Id == _fromAccountId &&
                    a.Balance == 0m &&
                    a.Withdrawn == 100m)),
            Times.Once);

        _accountRepository.Verify(r =>
                r.Update(It.Is<Account>(a =>
                    a.Id == _toAccountId &&
                    a.Balance == 100m &&
                    a.PaidIn == 100m)),
            Times.Once);
    }

    [Test]
    public void ShouldNotifyUserIfFundsAreLow()
    {
        var fromAccount = new Account
        {
            Id = _fromAccountId,
            Balance = 550m,
            Withdrawn = 0m,
            User = new User { Email = "fromEmail@mail.com" }
        };

        var toAccount = new Account
        {
            Id = _toAccountId,
            Balance = 0m,
            PaidIn = 0m,
            User = new User { Email = "toEmail@mail.com" }
        };

        _accountRepository.Setup(r => r.GetAccountById(_fromAccountId))
            .Returns(fromAccount);
        _accountRepository.Setup(r => r.GetAccountById(_toAccountId))
            .Returns(toAccount);

        _transfer.Execute(_fromAccountId, _toAccountId, 100m);

        _notificationService.Verify(n =>
                n.NotifyFundsLow("fromEmail@mail.com"),
            Times.Once);
    }

    [Test]
    public void ShouldNotifyUserIfPaidInAmountClose()
    {
        var fromAccount = new Account
        {
            Id = _fromAccountId,
            Balance = 550m,
            Withdrawn = 0m,
            User = new User { Email = "fromEmail@mail.com" }
        };

        var toAccount = new Account
        {
            Id = _toAccountId,
            Balance = 0m,
            PaidIn = 3400m,
            User = new User { Email = "toEmail@mail.com" }
        };

        _accountRepository.Setup(r => r.GetAccountById(_fromAccountId))
            .Returns(fromAccount);
        _accountRepository.Setup(r => r.GetAccountById(_toAccountId))
            .Returns(toAccount);

        _transfer.Execute(_fromAccountId, _toAccountId, 200m);

        _notificationService.Verify(n =>
                n.NotifyFundsLow("fromEmail@mail.com"),
            Times.Once);
    }

    [Test]
    public void ShouldNotAllowTransferIfMoneyTooLow()
    {
        var fromAccount = new Account
        {
            Id = _fromAccountId,
            Balance = 50m,
            Withdrawn = 0m,
            User = new User { Email = "fromEmail@mail.com" }
        };

        var toAccount = new Account
        {
            Id = _toAccountId,
            User = new User { Email = "toEmail@mail.com" }
        };

        _accountRepository.Setup(r => r.GetAccountById(_fromAccountId))
            .Returns(fromAccount);
        _accountRepository.Setup(r => r.GetAccountById(_toAccountId))
            .Returns(toAccount);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            _transfer.Execute(_fromAccountId, _toAccountId, 100m)
        );
        Assert.That(exception.Message, Is.EqualTo("Insufficient funds to make transfer"));
        
        _accountRepository.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        _notificationService.VerifyNoOtherCalls();
    }

    [Test]
    public void ShouldNotAllowTransferIfPaidInAmountReached()
    {
        var fromAccount = new Account
        {
            Id = _fromAccountId,
            Balance = 1000m,
            Withdrawn = 0m,
            User = new User { Email = "fromEmail@mail.com" }
        };

        var toAccount = new Account
        {
            Id = _toAccountId,
            Balance = 3900m,
            PaidIn = 3900m,
            User = new User { Email = "toEmail@mail.com" }
        };

        _accountRepository.Setup(r => r.GetAccountById(_fromAccountId))
            .Returns(fromAccount);
        _accountRepository.Setup(r => r.GetAccountById(_toAccountId))
            .Returns(toAccount);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            _transfer.Execute(_fromAccountId, _toAccountId, 200m)
        );
        Assert.That(exception.Message, Is.EqualTo("Account pay in limit reached"));
        
        _accountRepository.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        _notificationService.VerifyNoOtherCalls();
    }
}