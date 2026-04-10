using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public sealed class RenewalRequest
    {
        public RenewalRequest(int customerId, string planCode, int seatCount, string paymentMethod)
        {
            CustomerId = customerId;
            PlanCode = planCode;
            SeatCount = seatCount;
            PaymentMethod = paymentMethod;
        }

        public int CustomerId { get; }
        public string PlanCode { get; }
        public int SeatCount { get; }
        public string PaymentMethod { get; }
    }

    public sealed class RenewalContext
    {
        public RenewalContext(
            RenewalRequest request,
            Customer customer,
            SubscriptionPlan plan,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            Request = request;
            Customer = customer;
            Plan = plan;
            IncludePremiumSupport = includePremiumSupport;
            UseLoyaltyPoints = useLoyaltyPoints;
        }

        public RenewalRequest Request { get; }
        public Customer Customer { get; }
        public SubscriptionPlan Plan { get; }
        public bool IncludePremiumSupport { get; }
        public bool UseLoyaltyPoints { get; }
    }

    public sealed class DiscountResult
    {
        public DiscountResult(decimal amount, string note)
        {
            Amount = amount;
            Note = note;
        }

        public decimal Amount { get; }
        public string Note { get; }
    }

    public sealed class PricingBreakdown
    {
        public PricingBreakdown(
            decimal baseAmount,
            decimal discountAmount,
            decimal subtotalAfterDiscount,
            decimal supportFee,
            decimal paymentFee,
            decimal taxAmount,
            decimal finalAmount,
            string notes)
        {
            BaseAmount = baseAmount;
            DiscountAmount = discountAmount;
            SubtotalAfterDiscount = subtotalAfterDiscount;
            SupportFee = supportFee;
            PaymentFee = paymentFee;
            TaxAmount = taxAmount;
            FinalAmount = finalAmount;
            Notes = notes;
        }

        public decimal BaseAmount { get; }
        public decimal DiscountAmount { get; }
        public decimal SubtotalAfterDiscount { get; }
        public decimal SupportFee { get; }
        public decimal PaymentFee { get; }
        public decimal TaxAmount { get; }
        public decimal FinalAmount { get; }
        public string Notes { get; }
    }

    public sealed class NotesBuilder
    {
        private readonly List<string> _entries = new List<string>();

        public void Add(string note)
        {
            if (!string.IsNullOrWhiteSpace(note))
            {
                _entries.Add(note.Trim().TrimEnd(';'));
            }
        }

        public override string ToString()
        {
            return _entries.Count == 0 ? string.Empty : string.Join("; ", _entries) + ";";
        }
    }
}
