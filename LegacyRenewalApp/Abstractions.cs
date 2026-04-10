namespace LegacyRenewalApp
{
    public interface ICustomerRepository
    {
        Customer GetById(int customerId);
    }

    public interface ISubscriptionPlanRepository
    {
        SubscriptionPlan GetByCode(string code);
    }

    public interface ILegacyBillingGatewayAdapter
    {
        void SaveInvoice(RenewalInvoice invoice);
        void SendEmail(string email, string subject, string body);
    }

    public interface IRenewalRequestValidator
    {
        RenewalRequest Validate(int customerId, string planCode, int seatCount, string paymentMethod);
    }

    public interface IDiscountRule
    {
        DiscountResult Apply(RenewalContext context);
    }

    public interface ISupportFeePolicy
    {
        decimal Calculate(string planCode, bool includePremiumSupport, NotesBuilder notes);
    }

    public interface IPaymentFeePolicy
    {
        bool CanHandle(string paymentMethod);
        decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee, NotesBuilder notes);
    }

    public interface IPaymentFeeCalculator
    {
        decimal Calculate(string paymentMethod, decimal subtotalAfterDiscount, decimal supportFee, NotesBuilder notes);
    }

    public interface ITaxRateProvider
    {
        decimal GetRate(string country);
    }

    public interface IRenewalPricingService
    {
        PricingBreakdown Calculate(RenewalContext context);
    }

    public interface IRenewalInvoiceFactory
    {
        RenewalInvoice Create(RenewalContext context, PricingBreakdown pricing);
    }

    public interface IRenewalNotificationService
    {
        void SendInvoiceReadyNotification(Customer customer, RenewalInvoice invoice);
    }
}
