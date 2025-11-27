using System;

namespace DesafioTarget.Application
{
    public class InterestService
    {
        public decimal CalculateInterest(decimal originalValue, DateTime dueDate)
        {
            var today = DateTime.Now.Date;
            if (today <= dueDate)
            {
                return originalValue;
            }

            int daysDelay = (today - dueDate).Days;
            decimal interestRate = 0.025m;
            decimal interest = originalValue * interestRate * daysDelay;
            return originalValue + interest;
        }
    }
}
