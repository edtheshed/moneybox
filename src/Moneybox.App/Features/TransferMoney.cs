using Moneybox.App.DataAccess;
using Moneybox.App.Domain.Services;
using System;

namespace Moneybox.App.Features
{
    public class TransferMoney
    {
        private readonly IAccountRepository _accountRepository;
        private readonly INotificationService _notificationService;

        public TransferMoney(IAccountRepository accountRepository, INotificationService notificationService)
        {
            _accountRepository = accountRepository;
            _notificationService = notificationService;
        }

        public void Execute(Guid fromAccountId, Guid toAccountId, decimal amount)
        {
            var from = _accountRepository.GetAccountById(fromAccountId);
            var to = _accountRepository.GetAccountById(toAccountId);

            if (!from.CanWithdraw(amount))
                throw new InvalidOperationException("Insufficient funds to make transfer");

            if (from.WillBalanceBeLowAfter(amount))
                _notificationService.NotifyFundsLow(from.User.Email);

            if (!to.CanDeposit(amount))
                throw new InvalidOperationException("Account pay in limit reached");

            if (to.WillApproachPayInLimitAfter(amount))
                _notificationService.NotifyApproachingPayInLimit(to.User.Email);

            from.Withdraw(amount);
            to.Deposit(amount);

            _accountRepository.Update(from);
            _accountRepository.Update(to);
        }
    }
}
