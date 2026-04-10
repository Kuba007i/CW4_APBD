namespace LegacyRenewalApp
{
    public interface IRenewalPricingService
    {
        RenewalPricingResult Calculate(
            Customer customer,
            SubscriptionPlan plan,
            string normalizedPlanCode,
            int seatCount,
            string normalizedPaymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints);
    }
}