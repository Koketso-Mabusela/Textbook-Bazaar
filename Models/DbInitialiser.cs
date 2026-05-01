using Microsoft.EntityFrameworkCore;

namespace last_dance.Models
{
    public static class DbInitialiser
    {
        public static void Seed(ApplicationDbContext context)
        {
            context.Database.Migrate();

            if (context.Textbooks.Any())
                return; // already seeded

            var textbooks = new List<Textbook>
            {
                new Textbook
                {
                    Title = "Database Systems 101:intro to DB",
                    Price = 250,
                    Author = "Connolly",
                    ISBN = "1111",
                 
                },
                new Textbook
                {
                    Title = "CTPIP",
                    Price = 300,
                    Author = "Microsoft",
                    ISBN = "2222",
          
                },
                new Textbook
                {
                    Title = "Web Development B",
                    Price = 200,
                    Author = "Jake sparrow ",
                    ISBN = "3333",
                  
                }
            };

            context.Textbooks.AddRange(textbooks);
            context.SaveChanges();

            var offers = new List<Offer>
            {
                new Offer { Amount = 180, TextbookId = 1, BuyerId = "seed-user", IsAccepted = false },
                new Offer { Amount = 220, TextbookId = 2, BuyerId = "seed-user", IsAccepted = false }
            };

            context.Offers.AddRange(offers);
            context.SaveChanges();
        }
    }
}
