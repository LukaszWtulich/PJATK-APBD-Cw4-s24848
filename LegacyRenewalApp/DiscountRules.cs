namespace LegacyRenewalApp
{
    public class SegmentDiscountRule : IDiscountRule
    {
        public DiscountResult Apply(RenewalContext context)
        {
            decimal baseAmount = RenewalMath.CalculateBaseAmount(context.Plan, context.Request.SeatCount);
            string segment = context.Customer.Segment;

            if (segment == "Silver")
            {
                return new DiscountResult(baseAmount * 0.05m, "silver discount");
            }

            if (segment == "Gold")
            {
                return new DiscountResult(baseAmount * 0.10m, "gold discount");
            }

            if (segment == "Platinum")
            {
                return new DiscountResult(baseAmount * 0.15m, "platinum discount");
            }

            if (segment == "Education" && context.Plan.IsEducationEligible)
            {
                return new DiscountResult(baseAmount * 0.20m, "education discount");
            }

            return new DiscountResult(0m, string.Empty);
        }
    }

    public class YearsWithCompanyDiscountRule : IDiscountRule
    {
        public DiscountResult Apply(RenewalContext context)
        {
            decimal baseAmount = RenewalMath.CalculateBaseAmount(context.Plan, context.Request.SeatCount);
            int yearsWithCompany = context.Customer.YearsWithCompany;

            if (yearsWithCompany >= 5)
            {
                return new DiscountResult(baseAmount * 0.07m, "long-term loyalty discount");
            }

            if (yearsWithCompany >= 2)
            {
                return new DiscountResult(baseAmount * 0.03m, "basic loyalty discount");
            }

            return new DiscountResult(0m, string.Empty);
        }
    }

    public class SeatCountDiscountRule : IDiscountRule
    {
        public DiscountResult Apply(RenewalContext context)
        {
            decimal baseAmount = RenewalMath.CalculateBaseAmount(context.Plan, context.Request.SeatCount);
            int seatCount = context.Request.SeatCount;

            if (seatCount >= 50)
            {
                return new DiscountResult(baseAmount * 0.12m, "large team discount");
            }

            if (seatCount >= 20)
            {
                return new DiscountResult(baseAmount * 0.08m, "medium team discount");
            }

            if (seatCount >= 10)
            {
                return new DiscountResult(baseAmount * 0.04m, "small team discount");
            }

            return new DiscountResult(0m, string.Empty);
        }
    }

    public class LoyaltyPointsDiscountRule : IDiscountRule
    {
        public DiscountResult Apply(RenewalContext context)
        {
            if (!context.UseLoyaltyPoints || context.Customer.LoyaltyPoints <= 0)
            {
                return new DiscountResult(0m, string.Empty);
            }

            int pointsToUse = context.Customer.LoyaltyPoints > 200 ? 200 : context.Customer.LoyaltyPoints;
            return new DiscountResult(pointsToUse, $"loyalty points used: {pointsToUse}");
        }
    }
}
