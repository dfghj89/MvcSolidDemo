namespace MvcSolidDemo.Services
{
    public class ClearanceDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice)
        {
            return originalPrice * 0.8;
        }
    }
}