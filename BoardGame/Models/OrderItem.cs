using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGame.Models
{
    public class OrderItem
    {
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int BoardGameId { get; set; }
        public BoardGame BoardGame { get; set; } = null!;

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
