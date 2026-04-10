namespace LegacyRenewalApp
{
    public class CustomerRepositoryAdapter : ICustomerRepository
    {
        private readonly CustomerRepository _repository;

        public CustomerRepositoryAdapter()
        {
            _repository = new CustomerRepository();
        }

        public Customer GetById(int customerId)
        {
            return _repository.GetById(customerId);
        }
    }
}