using System;
using System.Collections.Generic;
using DesafioTarget.Domain;

namespace DesafioTarget.Application
{
    public class CommissionService
    {
        public Dictionary<string, decimal> CalculateCommissions(List<Sale> sales)
        {
            var commissions = new Dictionary<string, decimal>();

            foreach (var sale in sales)
            {
                decimal commissionRate = 0;
                if (sale.Value >= 500)
                {
                    commissionRate = 0.05m;
                }
                else if (sale.Value < 500 && sale.Value >= 100) // Explicit check for clarity based on rules
                {
                    commissionRate = 0.01m;
                }

                decimal commissionValue = sale.Value * commissionRate;

                if (commissions.ContainsKey(sale.Seller))
                {
                    commissions[sale.Seller] += commissionValue;
                }
                else
                {
                    commissions[sale.Seller] = commissionValue;
                }
            }

            return commissions;
        }
    }
}
