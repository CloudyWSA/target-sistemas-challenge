using System;

namespace DesafioTarget.Domain
{
    public class StockMovement
    {
        public Guid Id { get; set; }
        public int ProductId { get; set; }
        public string Description { get; set; } = null!;
        public MovementType Type { get; set; }
        public int Quantity { get; set; }
    }

    public enum MovementType
    {
        Entry,
        Exit
    }
}
