# Moneybox Money Withdrawal

The solution contains a .NET core library (Moneybox.App) which is structured into the following 3 folders:

* Domain - this contains the domain models for a user and an account, and a notification service.
* Features - this contains two operations, one which is implemented (transfer money) and another which isn't (withdraw money)
* DataAccess - this contains a repository for retrieving and saving an account (and the nested user it belongs to)

## The task

The task is to implement a money withdrawal in the WithdrawMoney.Execute(...) method in the features folder. For consistency, the logic should be the same as the TransferMoney.Execute(...) method i.e. notifications for low funds and exceptions where the operation is not possible. 

As part of this process however, you should look to refactor some of the code in the TransferMoney.Execute(...) method into the domain models, and make these models less susceptible to misuse. We're looking to make our domain models rich in behaviour and much more than just plain old objects, however we don't want any data persistance operations (i.e. data access repositories) to bleed into our domain. This should simplify the task of implementing WithdrawMoney.Execute(...).

## Guidelines

* The test should take about an hour to complete, although there is no strict time limit
* You should fork or copy this repository into your own public repository (Github, BitBucket etc.) before you do your work
* Your solution must build and any tests must pass
* You should not alter the notification service or the the account repository interfaces
* You may add unit/integration tests using a test framework (and/or mocking framework) of your choice
* You may edit this README.md if you want to give more details around your work (e.g. why you have done something a particular way, or anything else you would look to do but didn't have time)

Once you have completed test, zip up your solution, excluding any build artifacts to reduce the size, and email it back to our recruitment team.

Good luck!

## Solution

I have refactored the `TransferMoney` feature and implemented the `WithdrawMoney` feature. After the refactor of moving logic into the `Account` domain object, the transfer feature became quite streamlined. This made implementing withdrawals trivial.

The `Account.Withdraw()` and `Account.Deposit()` functions check if the account is in a state in which those calls are valid with the amount provided. The feature also checks this, in order to determine the success/fail of the operation, but by putting this check in the domain object as well, we protect against future calls to this account object, where the new feature may accidentally not check for success.

Ideally, I would want to add new functions to `IAccountRepository`, that can retrieve a list of accounts and save a list of accounts. This would reduce the amount of calls to the database, as well as ensure consistency of the transfer. If the application were to break between the 2 repo update calls, we would end up in a broken state, due to no transaction being present for these 2 calls. But the guidelines prevented modifying the repo interface. 

I chose to add comprehensive unit tests using nUnit and Moq. These allowed me to refactor without changing the functionality of the feature. I also added unit tests for the `Account`. 
