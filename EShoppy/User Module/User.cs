using EShoppy.User_Module.Interfaces;
using EShoppy.Finantial_Module.Interfaces;
using EShoppy.Transactional_Module.Interfaces;
using System;
using System.Collections.Generic;

namespace EShoppy.User_Module
{
    public class User : IUser
    {
        public Guid ID { get; set; }
        public List<ITransaction> ListOfBuyingTransaction { get; set; }
        public List<ITransaction> ListOfSellingTransaction { get; set; }
        public List<IAccount> ListOfAccounts { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Place { get; set; }

        public User(string firstName, string lastName, string email, string password, DateTime dateOfBirth, string place)
        {
            ID = Guid.NewGuid();
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Password = password;
            DateOfBirth = dateOfBirth;
            Place = place;
            ListOfBuyingTransaction = new List<ITransaction>();
            ListOfSellingTransaction = new List<ITransaction>();
            ListOfAccounts = new List<IAccount>();
        }

        public User(string firstName, string lastName, string email, string password, DateTime dateOfBirth, string place, List<IAccount> accounts)
            : this(firstName, lastName, email, password, dateOfBirth, place)
        {
            ListOfAccounts = accounts ?? new List<IAccount>();
        }
    }
}
