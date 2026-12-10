using BoardGame.Models;

namespace BoardGame.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext dbContext)
        {
           
            if (dbContext.Customers.Any() || dbContext.BoardGames.Any())
            {
                return;
            }


            var strategy = new Category { Name = "Стратегически" };
            var family = new Category { Name = "Семейни" };
            var card = new Category { Name = "Картови" };

            var catan = new BoardGame.Models.BoardGame
            {
                Name = "Catan",
                Price = 79.90m,
                StockQuantity = 15
            };

            var ticketToRide = new BoardGame.Models.BoardGame
            {
                Name = "Ticket to Ride",
                Price = 89.00m,
                StockQuantity = 10
            };

            var uno = new BoardGame.Models.BoardGame
            {
                Name = "UNO",
                Price = 19.50m,
                StockQuantity = 30
            };

           
            var gameCategories = new List<BoardGameCategory>
            {
                new() { BoardGame = catan, Category = strategy },
                new() { BoardGame = catan, Category = family },
                new() { BoardGame = ticketToRide, Category = family },
                new() { BoardGame = uno, Category = card },
                new() { BoardGame = uno, Category = family }
            };

     
            var customer1 = new Customer
            {
                Name = "Berk Manolov",
                Email = "berk.manolov@example.com",
                Address = "123 Main St, Anytown, USA"
            };

            var customer2 = new Customer
            {
                Name = "Иван Петров",
                Email = "ivan.petrov@example.com",
                Address = "гр. София, ул. Витоша 15"
            };

        
            var order1 = new Order
            {
                Customer = customer1,
                OrderDate = DateTime.Now
            };

            var order2 = new Order
            {
                Customer = customer2,
                OrderDate = DateTime.Now.AddDays(-1)
            };

          
            var orderItems = new List<OrderItem>
            {
                new() { Order = order1, BoardGame = catan, Quantity = 1, UnitPrice = catan.Price },
                new() { Order = order1, BoardGame = uno, Quantity = 2, UnitPrice = uno.Price },
                new() { Order = order2, BoardGame = ticketToRide, Quantity = 1, UnitPrice = ticketToRide.Price }
            };

            dbContext.BoardGameCategories.AddRange(gameCategories);
            dbContext.OrderItems.AddRange(orderItems);

            dbContext.SaveChanges();
        }
    }
}