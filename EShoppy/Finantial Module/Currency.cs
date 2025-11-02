using EShoppy.Finantial_Module.Interfaces;
using System;

namespace EShoppy.Finantial_Module
{
    public abstract class Currency : ICurrency
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public double Value { get; set; }

        protected Currency(string name, string code, double value)
        {
            ID = Guid.NewGuid();
            Name = name;
            Code = code;
            Value = value;
        }
    }

    public class Euro : Currency
    {
        public Euro() : base("Euro", "EUR", 117.0) { }
    }

    public class Dollar : Currency
    {
        public Dollar() : base("US Dollar", "USD", 110.0) { }
    }

    public class AustralianDollar : Currency
    {
        public AustralianDollar() : base("Australian Dollar", "AUD", 72.0) { }
    }

    public class KuwaitiDinar : Currency
    {
        public KuwaitiDinar() : base("Kuwaiti Dinar", "KWD", 360.0) { }
    }

    public class SerbianDinar : Currency
    {
        public SerbianDinar() : base("Serbian Dinar", "RSD", 1.0) { }
    }
}
