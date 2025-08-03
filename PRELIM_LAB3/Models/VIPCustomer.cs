namespace PRELIM_LAB3.Models
{
    public class VipCustomer : Customer
    {
        public bool IsVip { get; set; }

        public override string GetDescription()
        {
            return $"VIP Customer, {GetFullName()} {GetAge()} {CustomerId}";
        }
    }
}
