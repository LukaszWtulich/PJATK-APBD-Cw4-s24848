using System;
using System.Collections.Generic;
using System.Linq;

namespace LegacyRenewalApp
{
    public static class RenewalMath
    {
        public static decimal CalculateBaseAmount(SubscriptionPlan plan, int seatCount)
        {
            return (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
        }

        public static decimal RoundMoney(decimal amount)
        {
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }
    }

    public class SupportFeePolicy : ISupportFeePolicy
    {
        public decimal Calculate(string planCode, bool includePremiumSupport, NotesBuilder notes)
        {
            if (!includePremiumSupport)
            {
                return 0m;
            }

            decimal supportFee = 0m;
            if (planCode == "START")
            {
                supportFee = 250m;
            }
            else if (planCode == "PRO")
            {
                supportFee = 400m;
            }
            else if (planCode == "ENTERPRISE")
            {
                supportFee = 700m;
            }

            notes.Add("premium support included");
            return supportFee;
        }
    }

    public class CardPaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string paymentMethod) => paymentMethod == "CARD";

        public decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee, NotesBuilder notes)
        {
            notes.Add("card payment fee");
            return (subtotalAfterDiscount + supportFee) * 0.02m;
        }
    }

    public class BankTransferPaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string paymentMethod) => paymentMethod == "BANK_TRANSFER";

        public decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee, NotesBuilder notes)
        {
            notes.Add("bank transfer fee");
            return (subtotalAfterDiscount + supportFee) * 0.01m;
        }
    }

    public class PaypalPaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string paymentMethod) => paymentMethod == "PAYPAL";

        public decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee, NotesBuilder notes)
        {
            notes.Add("paypal fee");
            return (subtotalAfterDiscount + supportFee) * 0.035m;
        }
    }

    public class InvoicePaymentFeePolicy : IPaymentFeePolicy
    {
        public bool CanHandle(string paymentMethod) => paymentMethod == "INVOICE";

        public decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee, NotesBuilder notes)
        {
            notes.Add("invoice payment");
            return 0m;
        }
    }

    public class PaymentFeeCalculator : IPaymentFeeCalculator
    {
        private readonly IReadOnlyCollection<IPaymentFeePolicy> _policies;

        public PaymentFeeCalculator(IEnumerable<IPaymentFeePolicy> policies)
        {
            _policies = policies.ToList();
        }

        public decimal Calculate(string paymentMethod, decimal subtotalAfterDiscount, decimal supportFee, NotesBuilder notes)
        {
            IPaymentFeePolicy policy = _policies.FirstOrDefault(candidate => candidate.CanHandle(paymentMethod));
            if (policy == null)
            {
                throw new ArgumentException("Unsupported payment method");
            }

            return policy.Calculate(subtotalAfterDiscount, supportFee, notes);
        }
    }

    public class TaxRateProvider : ITaxRateProvider
    {
        public decimal GetRate(string country)
        {
            if (country == "Poland")
            {
                return 0.23m;
            }

            if (country == "Germany")
            {
                return 0.19m;
            }

            if (country == "Czech Republic")
            {
                return 0.21m;
            }

            if (country == "Norway")
            {
                return 0.25m;
            }

            return 0.20m;
        }
    }
}
