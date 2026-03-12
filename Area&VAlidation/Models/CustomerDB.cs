namespace Area_VAlidation.Models
{
    public class CustomerDB : ICustomerDB
    {
        public List<Customer> AllCustomers()
        {
            return new List<Customer>()
            { 
                new Customer() { Id=1, Name="pankaj",Address="pune"},
                new Customer() { Id=2, Name="pranali",Address="sangli"},
                new Customer() { Id=3, Name="abhi",Address="satara"}

            };
        }
    }
}
