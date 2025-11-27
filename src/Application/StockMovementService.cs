using System;
using System.Collections.Generic;
using System.Linq;
using DesafioTarget.Domain;

namespace DesafioTarget.Application
{
    public class StockMovementService
    {
        public Dictionary<int, int> ProcessMovements(List<Product> products, List<StockMovement> movements)
        {
            var stock = products.ToDictionary(p => p.Id, p => p.StockQuantity);
            var sortedMovements = movements.OrderBy(m => m.Id).ToList();

            foreach (var movement in sortedMovements)
            {
                if (!stock.ContainsKey(movement.ProductId))
                {
                    stock[movement.ProductId] = 0;
                }

                if (movement.Type == MovementType.Entry)
                {
                    stock[movement.ProductId] += movement.Quantity;
                }
                else if (movement.Type == MovementType.Exit)
                {
                    if (stock[movement.ProductId] < movement.Quantity)
                    {
                        throw new InvalidOperationException($"Insufficient stock for product {movement.ProductId}. Current: {stock[movement.ProductId]}, Required: {movement.Quantity}");
                    }
                    stock[movement.ProductId] -= movement.Quantity;
                }
            }

            return stock;
        }
    }
}
