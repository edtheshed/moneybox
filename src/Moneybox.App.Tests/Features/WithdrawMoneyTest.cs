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
    private Mock<IAccountRepository> _accountRepository;
    private Mock<INotificationService> _notificationService;
    private WithdrawMoney _withdraw;

    private readonly Guid _accountId = Guid.NewGuid();

    [SetUp]
    public void SetUp()
    {
        _accountRepository = new Mock<IAccountRepository>();
        _notificationService = new Mock<INotificationService>();
        _withdraw = new WithdrawMoney(_accountRepository.Object, _notificationService.Object);
    }

    [Test]
    public void ShouldWithdrawMoneyFromAccount()
    {
        var account = new Account
        {
            Id = _accountId,
            Balance = 100m,
            Withdrawn = 0m,
            PaidIn = 0m,
            User = new User { Email = "fromEmail@mail.com" }
        };
        
        _accountRepository.Setup(r => r.GetAccountById(_accountId))
            .Returns(account);

        _withdraw.Execute(_accountId, 100m);

        _accountRepository.Verify(r => r.GetAccountById(_accountId), Times.Once);

        _accountRepository.Verify(r =>
                r.Update(It.Is<Account>(a =>
                    a.Id == _accountId &&
                    a.Balance == 0m &&
                    a.Withdrawn == 100m)),
            Times.Once);
    }

    [Test]
    public void ShouldNotifyUserIfFundsAreLow()
    {
        var fromAccount = new Account
        {
            Id = _accountId,
            Balance = 550m,
            Withdrawn = 0m,
            User = new User { Email = "fromEmail@mail.com" }
        };

        _accountRepository.Setup(r => r.GetAccountById(_accountId))
            .Returns(fromAccount);

        _withdraw.Execute(_accountId, 100m);

        _notificationService.Verify(n =>
                n.NotifyFundsLow("fromEmail@mail.com"),
            Times.Once);
    }
    
    [Test]
    public void ShouldNotAllowWithdrawIfMoneyTooLow()
    {
        var fromAccount = new Account
        {
            Id = _accountId,
            Balance = 50m,
            Withdrawn = 0m,
            User = new User { Email = "fromEmail@mail.com" }
        };

        _accountRepository.Setup(r => r.GetAccountById(_accountId))
            .Returns(fromAccount);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            _withdraw.Execute(_accountId, 100m)
        );
        Assert.That(exception.Message, Is.EqualTo("Insufficient funds to make withdrawal"));
        
        _accountRepository.Verify(r => r.Update(It.IsAny<Account>()), Times.Never);
        _notificationService.VerifyNoOtherCalls();
    }
}
