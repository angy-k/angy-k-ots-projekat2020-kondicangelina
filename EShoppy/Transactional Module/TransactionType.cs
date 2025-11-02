using EShoppy.Transactional_Module.Interfaces;
using System;

namespace EShoppy.Transactional_Module
{
    public class TransactionType : ITransactionType
    {
        public Guid ID { get; set; }
        public string Description { get; set; }

        public TransactionType(string description)
        {
            ID = Guid.NewGuid();
            Description = description;
        }
    }

    // Predefined transaction types
    public class FullPaymentType : TransactionType
    {
        public FullPaymentType() : base("Full Payment - Complete amount paid immediately") { }
    }

    public class InstallmentPaymentType : TransactionType
    {
        public InstallmentPaymentType() : base("Installment Payment - 3 monthly payments, no interest") { }
    }
}
