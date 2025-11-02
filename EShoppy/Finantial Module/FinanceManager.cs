using EShoppy.Finantial_Module.Interfaces;
using EShoppy.User_Module.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EShoppy.Finantial_Module
{
    public class FinanceManager : IFinanceManager
    {
        private List<IAccount> _accounts;
        private List<IBank> _banks;
        private List<ICredit> _credits;
        private List<ICurrency> _currencies;

        public FinanceManager()
        {
            _accounts = new List<IAccount>();
            _banks = new List<IBank>();
            _credits = new List<ICredit>();
            _currencies = new List<ICurrency>
            {
                new SerbianDinar(),
                new Euro(),
                new Dollar(),
                new AustralianDollar(),
                new KuwaitiDinar()
            };
        }

        public IAccount CreateAccount(string accountNumber, IBank bank, double balance, double creditPayment, bool creditAvailable)
        {
            var account = new Account(accountNumber, bank, balance, creditPayment, creditAvailable);
            _accounts.Add(account);
            bank.ListOfAccounts.Add(account);
            return account;
        }

        public void CreateBank(string name, string address, List<ICredit> credits, string accountPreffix, List<IAccount> accounts, double minCreditAmount, double maxCreditAmount, int maxCreditYear)
        {
            var bank = new Bank(name, address, accountPreffix, minCreditAmount, maxCreditAmount, maxCreditYear);
            if (credits != null)
                bank.ListOfCredits.AddRange(credits);
            if (accounts != null)
                bank.ListOfAccounts.AddRange(accounts);
            _banks.Add(bank);
        }

        public void CreateCredit(string name, double interest, ICurrency currency, IBank bank, int minYear)
        {
            var credit = new Credit(name, interest, currency, bank, minYear);
            _credits.Add(credit);
            bank.ListOfCredits.Add(credit);
        }

        public IAccount GetAccountByID(Guid accountID)
        {
            return _accounts.FirstOrDefault(a => a.ID == accountID);
        }

        public void AskCredit(Guid clientID, Guid creditID, int years)
        {
            try
            {
                // Get client by ID (this would need to be injected or passed differently in real implementation)
                var client = GetClientByID(clientID);
                if (client == null)
                {
                    LogError("Client not found");
                    SendEmail(clientID, "Credit request rejected - client not found");
                    return;
                }

                // Get client's account
                var account = client.ListOfAccounts.FirstOrDefault();
                if (account == null)
                {
                    LogError("Client has no accounts");
                    SendEmail(clientID, "Credit request rejected - no accounts found");
                    return;
                }

                // Check if credit is available on account
                if (!account.CreditAvailable)
                {
                    LogError("Credit not available for this account");
                    SendEmail(clientID, "Credit request rejected - credit not available");
                    return;
                }

                // Get requested credit
                var credit = _credits.FirstOrDefault(c => c.ID == creditID);
                if (credit == null)
                {
                    LogError("Credit type not found");
                    SendEmail(clientID, "Credit request rejected - credit type not found");
                    return;
                }

                // Check if bank offers this credit
                if (!account.Bank.ListOfCredits.Any(c => c.ID == creditID))
                {
                    LogError("Bank does not offer this credit type");
                    SendEmail(clientID, "Credit request rejected - bank does not offer this credit");
                    return;
                }

                // Check credit amount and year constraints
                var requestedAmount = CalculateCreditAmount(creditID, years); // This would need proper implementation
                if (requestedAmount < account.Bank.MinimumCreditAmount || 
                    requestedAmount > account.Bank.MaximumCreditAmount ||
                    years > account.Bank.MaximumCreditYear ||
                    years < credit.MinimumYear)
                {
                    LogError("Credit amount or year constraints not met");
                    SendEmail(clientID, "Credit request rejected - constraints not met");
                    return;
                }

                // Approve credit
                var creditWithInterest = requestedAmount * (1 + credit.Interest);
                account.Balance += requestedAmount;
                account.CreditPayment += creditWithInterest;
                
                SendEmail(clientID, "Credit approved and funds added to your account");
            }
            catch (Exception ex)
            {
                LogError($"Error processing credit request: {ex.Message}");
                SendEmail(clientID, "Credit request rejected - system error");
            }
        }

        public void AccountPayment(Guid accountID, double amount)
        {
            var account = GetAccountByID(accountID);
            if (account != null)
            {
                account.Balance += amount;
            }
        }

        public void CreditPayment(Guid accountID, double amount)
        {
            var account = GetAccountByID(accountID);
            if (account != null)
            {
                account.CreditPayment = Math.Max(0, account.CreditPayment - amount);
            }
        }

        public double Convert(ICurrency currency, double amount)
        {
            if (currency.Code == "RSD")
                return amount;
            
            return amount * currency.Value;
        }

        public double CheckBalance(Guid accountID)
        {
            var account = GetAccountByID(accountID);
            return account?.Balance ?? 0.0;
        }

        // Helper methods (these would typically be injected dependencies)
        private IClient GetClientByID(Guid clientID)
        {
            // This would typically be injected or come from a client manager
            // For now, returning null to indicate this needs proper dependency injection
            return null;
        }

        private void LogError(string message)
        {
            // Log error implementation
            Console.WriteLine($"ERROR: {message}");
        }

        private void SendEmail(Guid clientID, string message)
        {
            // Email sending implementation
            Console.WriteLine($"EMAIL to {clientID}: {message}");
        }

        private double CalculateCreditAmount(Guid creditID, int years)
        {
            // This would contain business logic to calculate credit amount based on credit type and years
            // For now, returning a default amount
            return 100000.0;
        }
    }
}
