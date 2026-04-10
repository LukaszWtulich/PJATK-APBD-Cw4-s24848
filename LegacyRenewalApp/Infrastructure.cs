namespace LegacyRenewalApp
{
    public class LegacyBillingGatewayAdapter : ILegacyBillingGatewayAdapter
    {
        public void SaveInvoice(RenewalInvoice invoice)
        {
            LegacyBillingGateway.SaveInvoice(invoice);
        }

        public void SendEmail(string email, string subject, string body)
        {
            LegacyBillingGateway.SendEmail(email, subject, body);
        }
    }

    public class RenewalNotificationService : IRenewalNotificationService
    {
        private readonly ILegacyBillingGatewayAdapter _billingGateway;

        public RenewalNotificationService(ILegacyBillingGatewayAdapter billingGateway)
        {
            _billingGateway = billingGateway;
        }

        public void SendInvoiceReadyNotification(Customer customer, RenewalInvoice invoice)
        {
            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                return;
            }

            string subject = "Subscription renewal invoice";
            string body =
                $"Hello {customer.FullName}, your renewal for plan {invoice.PlanCode} " +
                $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

            _billingGateway.SendEmail(customer.Email, subject, body);
        }
    }
}
