using EShoppy.User_Module.Interfaces;
using EShoppy.Finantial_Module.Interfaces;
using EShoppy.Transactional_Module.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EShoppy.User_Module
{
    public class ClientManager : IClientManager
    {
        private ShoppingClient _shoppingClient;
        private IFinanceManager _financeManager;

        public ClientManager(IFinanceManager financeManager)
        {
            _shoppingClient = new ShoppingClient();
            _financeManager = financeManager ?? throw new ArgumentNullException(nameof(financeManager));
        }

        public void RegisterUser(string firstName, string lastName, string email, string password, string place, DateTime dateOfBirth, List<IAccount> accounts)
        {
            var user = new User(firstName, lastName, email, password, dateOfBirth, place, accounts);
            _shoppingClient.ListOfClients.Add(user);
        }

        public void RegisterOrg(string name, string PIB, string place, DateTime dateOfBirth, List<IAccount> accounts)
        {
            var organization = new Organization(name, PIB, place, dateOfBirth, accounts);
            _shoppingClient.ListOfClients.Add(organization);
        }

        public void ChangeUserAccount(IUser user, List<IAccount> accounts)
        {
            if (user != null && accounts != null)
            {
                user.ListOfAccounts = accounts;
            }
        }

        public void ChangeOrgAccount(IOrganization organization, List<IAccount> accounts)
        {
            if (organization != null && accounts != null)
            {
                organization.ListOfAccounts = accounts;
            }
        }

        public List<ITransaction> SearchHistory(IClient client, DateTime? date, int? transType, int? rating)
        {
            if (client == null)
                return new List<ITransaction>();

            var allTransactions = new List<ITransaction>();
            
            // Add buying and selling transactions
            allTransactions.AddRange(client.ListOfBuyingTransaction);
            allTransactions.AddRange(client.ListOfSellingTransaction);

            // Apply filters
            var filteredTransactions = allTransactions.AsEnumerable();

            if (date.HasValue)
            {
                filteredTransactions = filteredTransactions.Where(t => t.Date >= date.Value);
            }

            if (transType.HasValue)
            {
                if (transType.Value == 0) // Buying transactions only
                {
                    filteredTransactions = client.ListOfBuyingTransaction.AsEnumerable();
                }
                else if (transType.Value == 1) // Selling transactions only
                {
                    filteredTransactions = client.ListOfSellingTransaction.AsEnumerable();
                }
            }

            if (rating.HasValue)
            {
                filteredTransactions = filteredTransactions.Where(t => t.Rating == rating.Value);
            }

            return filteredTransactions.ToList();
        }

        public IClient GetClientByID(Guid clientID)
        {
            return _shoppingClient.ListOfClients.FirstOrDefault(c => c.ID == clientID);
        }

        public void AddFunds(IClient client, double amount, ICurrency currency)
        {
            try
            {
                // Step a: Get account based on client's account number
                var account = client?.ListOfAccounts?.FirstOrDefault();
                if (account == null)
                {
                    LogError("Client has no accounts");
                    return;
                }

                // Step b: Get client type
                bool isOrganization = client is IOrganization;

                // Step c: Convert currency to RSD if necessary
                double amountInRSD = _financeManager.Convert(currency, amount);

                // Step d: Check organization minimum deposit requirement
                if (isOrganization && amountInRSD < 10000.0)
                {
                    LogError($"Organization deposit must be at least 10,000 RSD. Attempted: {amountInRSD} RSD");
                    return;
                }

                // Step e: Check if user has approved credit
                bool hasCredit = account.CreditAvailable && account.CreditPayment > 0;

                if (hasCredit)
                {
                    // Step f: User has credit - pay credit debt first
                    // Step f.i: Reduce credit debt
                    _financeManager.CreditPayment(account.ID, amountInRSD);
                    
                    // Step f.ii: Send email about credit payment
                    SendEmail(client.ID, $"Credit payment of {amountInRSD} RSD has been applied to your account. Remaining debt: {account.CreditPayment} RSD");
                }
                else
                {
                    // Step g: User has no credit - add to account balance
                    _financeManager.AccountPayment(account.ID, amountInRSD);
                    SendEmail(client.ID, $"Funds of {amountInRSD} RSD have been added to your account. New balance: {account.Balance} RSD");
                }
            }
            catch (Exception ex)
            {
                LogError($"Error in AddFunds: {ex.Message}");
            }
        }

        // Helper methods for accessing internal collections (useful for testing)
        public List<IClient> GetAllClients()
        {
            return _shoppingClient.ListOfClients.ToList();
        }

        public int GetClientCount()
        {
            return _shoppingClient.ListOfClients.Count;
        }

        // Helper methods for external dependencies (these would typically be injected)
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
    }
}
