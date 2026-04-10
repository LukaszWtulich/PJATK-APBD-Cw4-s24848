using System;

namespace LegacyRenewalApp
{
    public class RenewalInvoiceFactory : IRenewalInvoiceFactory
    {
        public RenewalInvoice Create(RenewalContext context, PricingBreakdown pricing)
        {
            DateTime generatedAt = DateTime.UtcNow;

            return new RenewalInvoice
            {
                InvoiceNumber = $"INV-{generatedAt:yyyyMMdd}-{context.Request.CustomerId}-{context.Request.PlanCode}",
                CustomerName = context.Customer.FullName,
                PlanCode = context.Request.PlanCode,
                PaymentMethod = context.Request.PaymentMethod,
                SeatCount = context.Request.SeatCount,
                BaseAmount = RenewalMath.RoundMoney(pricing.BaseAmount),
                DiscountAmount = RenewalMath.RoundMoney(pricing.DiscountAmount),
                SupportFee = RenewalMath.RoundMoney(pricing.SupportFee),
                PaymentFee = RenewalMath.RoundMoney(pricing.PaymentFee),
                TaxAmount = RenewalMath.RoundMoney(pricing.TaxAmount),
                FinalAmount = RenewalMath.RoundMoney(pricing.FinalAmount),
                Notes = pricing.Notes.Trim(),
                GeneratedAt = generatedAt
            };
        }
    }
}
