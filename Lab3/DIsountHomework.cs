using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    using System;

    
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double amount);
    }

    
    public class DiscountYouArePointlessAndWeDontCareAboutYouDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount)
        {
            return amount;
        }
    }

   
    public class DiscountSilverDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount)
        {
            return amount * 0.9; 
        }
    }

   
    public class DiscountGoldDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount)
        {
            return amount * 0.8;
        }
    }

    
    public class DiscountPlatinumDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double amount)
        {
            return amount * 0.7; 
        }
    }
    public class DiscountYOUDARETOWANTEVENMORE : IDiscountStrategy
    {
        public double ApplyDiscount(double amount)
        {
            return amount * 0.69420; 
        }
    }


    public class DiscountCalculator
    {
        private readonly IDiscountStrategy _discountStrategy;

        public DiscountCalculator(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public double CalculateDiscount(double amount)
        {
            return _discountStrategy.ApplyDiscount(amount);
        }
    }

}
