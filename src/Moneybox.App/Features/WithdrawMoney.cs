using Moneybox.App.DataAccess;
using Moneybox.App.Domain.Services;
using System;

namespace Moneybox.App.Features
{
    public class WithdrawMoney
    {
        private readonly IAccountRepository _accountRepository;
        private readonly INotificationService _notificationService;

        public WithdrawMoney(IAccountRepository accountRepository, INotificationService notificationService)
        {
            _accountRepository = accountRepository;
            _notificationService = notificationService;
        }

        public void Execute(Guid fromAccountId, decimal amount)
        {
            var from = _accountRepository.GetAccountById(fromAccountId);

            if (!from.CanWithdraw(amount))
                throw new InvalidOperationException("Insufficient funds to make withdrawal");

            if (from.WillBalanceBeLowAfter(amount))
                _notificationService.NotifyFundsLow(from.User.Email);
            
            from.Withdraw(amount);

            _accountRepository.Update(from);
        }
    }
}
