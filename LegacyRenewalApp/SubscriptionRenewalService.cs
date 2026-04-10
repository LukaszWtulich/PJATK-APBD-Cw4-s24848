using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly IRenewalRequestValidator _validator;
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _planRepository;
        private readonly IRenewalPricingService _pricingService;
        private readonly IRenewalInvoiceFactory _invoiceFactory;
        private readonly ILegacyBillingGatewayAdapter _billingGateway;
        private readonly IRenewalNotificationService _notificationService;

        public SubscriptionRenewalService()
            : this(
                new RenewalRequestValidator(),
                new CustomerRepository(),
                new SubscriptionPlanRepository(),
                CreatePricingService(),
                new RenewalInvoiceFactory(),
                new LegacyBillingGatewayAdapter(),
                new RenewalNotificationService(new LegacyBillingGatewayAdapter()))
        {
        }

        public SubscriptionRenewalService(
            IRenewalRequestValidator validator,
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository planRepository,
            IRenewalPricingService pricingService,
            IRenewalInvoiceFactory invoiceFactory,
            ILegacyBillingGatewayAdapter billingGateway,
            IRenewalNotificationService notificationService)
        {
            _validator = validator;
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _pricingService = pricingService;
            _invoiceFactory = invoiceFactory;
            _billingGateway = billingGateway;
            _notificationService = notificationService;
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            RenewalRequest request = _validator.Validate(customerId, planCode, seatCount, paymentMethod);
            Customer customer = _customerRepository.GetById(request.CustomerId);
            SubscriptionPlan plan = _planRepository.GetByCode(request.PlanCode);

            if (!customer.IsActive)
            {
                throw new System.InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            var context = new RenewalContext(request, customer, plan, includePremiumSupport, useLoyaltyPoints);
            PricingBreakdown pricing = _pricingService.Calculate(context);
            RenewalInvoice invoice = _invoiceFactory.Create(context, pricing);

            _billingGateway.SaveInvoice(invoice);
            _notificationService.SendInvoiceReadyNotification(customer, invoice);

            return invoice;
        }

        private static IRenewalPricingService CreatePricingService()
        {
            var discountRules = new List<IDiscountRule>
            {
                new SegmentDiscountRule(),
                new YearsWithCompanyDiscountRule(),
                new SeatCountDiscountRule(),
                new LoyaltyPointsDiscountRule()
            };

            var paymentPolicies = new List<IPaymentFeePolicy>
            {
                new CardPaymentFeePolicy(),
                new BankTransferPaymentFeePolicy(),
                new PaypalPaymentFeePolicy(),
                new InvoicePaymentFeePolicy()
            };

            return new RenewalPricingService(
                discountRules,
                new SupportFeePolicy(),
                new PaymentFeeCalculator(paymentPolicies),
                new TaxRateProvider());
        }
    }
}
