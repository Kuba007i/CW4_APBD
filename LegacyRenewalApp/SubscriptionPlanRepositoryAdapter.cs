namespace LegacyRenewalApp
{
    public class SubscriptionPlanRepositoryAdapter : ISubscriptionPlanRepository
    {
        private readonly SubscriptionPlanRepository _repository;

        public SubscriptionPlanRepositoryAdapter()
        {
            _repository = new SubscriptionPlanRepository();
        }

        public SubscriptionPlan GetByCode(string planCode)
        {
            return _repository.GetByCode(planCode);
        }
    }
}