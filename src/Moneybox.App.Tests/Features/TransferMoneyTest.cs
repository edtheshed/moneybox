using System;
using Moneybox.App.DataAccess;
using Moneybox.App.Domain.Services;
using Moneybox.App.Features;
using Moq;
using NUnit.Framework;

namespace Moneybox.App.Tests.Features;

[TestFixture]
[TestOf(typeof(TransferMoney))]
public class TransferMoneyTest
{
    [Test]
    public void ShouldTransferMoneyFromAccountToAccount()
    {
        Guid fromAccountId = Guid.NewGuid();
        Guid toAccountId = Guid.NewGuid();
        var fromAccount = new Account()
        {
            Id = fromAccountId,
            Balance = 100m,
            User =  new User()
            {
                Email = "fromEmail@mail.com"
            }
        };
        var toAccount = new Account()
        {
            Id = toAccountId,
            Balance = 0m,
            User =  new User()
            {
                Email = "toEmail@mail.com"
            }
        };;
        
        var accountRepository = new Mock<IAccountRepository>();
        accountRepository.Setup(repo => repo.GetAccountById(fromAccountId))
            .Returns(fromAccount);
        accountRepository.Setup(repo => repo.GetAccountById(toAccountId))
            .Returns(toAccount);

        var notificationService = new Mock<INotificationService>();
        var transfer = new TransferMoney(accountRepository.Object, notificationService.Object);

        transfer.Execute(fromAccountId, toAccountId, 100m);

        accountRepository.Verify(r => r.GetAccountById(fromAccountId), Times.Once);
        accountRepository.Verify(r => r.GetAccountById(toAccountId), Times.Once);

        accountRepository.Verify(repo =>
                repo.Update(It.Is<Account>(a =>
                    a.Id == fromAccountId &&
                    a.Balance == 0m
                )),
            Times.Once);

        accountRepository.Verify(repo =>
                repo.Update(It.Is<Account>(a =>
                    a.Id == toAccountId &&
                    a.Balance == 100m
                )),
            Times.Once);
    }
}
