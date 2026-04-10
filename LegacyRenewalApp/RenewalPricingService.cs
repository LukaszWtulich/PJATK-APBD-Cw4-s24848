using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class RenewalPricingService : IRenewalPricingService
    {
        private readonly IReadOnlyCollection<IDiscountRule> _discountRules;
        private readonly ISupportFeePolicy _supportFeePolicy;
        private readonly IPaymentFeeCalculator _paymentFeeCalculator;
        private readonly ITaxRateProvider _taxRateProvider;

        public RenewalPricingService(
            IEnumerable<IDiscountRule> discountRules,
            ISupportFeePolicy supportFeePolicy,
            IPaymentFeeCalculator paymentFeeCalculator,
            ITaxRateProvider taxRateProvider)
        {
            _discountRules = new List<IDiscountRule>(discountRules);
            _supportFeePolicy = supportFeePolicy;
            _paymentFeeCalculator = paymentFeeCalculator;
            _taxRateProvider = taxRateProvider;
        }

        public PricingBreakdown Calculate(RenewalContext context)
        {
            decimal baseAmount = RenewalMath.CalculateBaseAmount(context.Plan, context.Request.SeatCount);
            var notes = new NotesBuilder();
            decimal discountAmount = 0m;

            foreach (IDiscountRule discountRule in _discountRules)
            {
                DiscountResult result = discountRule.Apply(context);
                discountAmount += result.Amount;
                notes.Add(result.Note);
            }

            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes.Add("minimum discounted subtotal applied");
            }

            decimal supportFee = _supportFeePolicy.Calculate(context.Request.PlanCode, context.IncludePremiumSupport, notes);
            decimal paymentFee = _paymentFeeCalculator.Calculate(context.Request.PaymentMethod, subtotalAfterDiscount, supportFee, notes);
            decimal taxRate = _taxRateProvider.GetRate(context.Customer.Country);
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes.Add("minimum invoice amount applied");
            }

            return new PricingBreakdown(
                baseAmount,
                discountAmount,
                subtotalAfterDiscount,
                supportFee,
                paymentFee,
                taxAmount,
                finalAmount,
                notes.ToString());
        }
    }
}
