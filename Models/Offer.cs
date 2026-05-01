using System.ComponentModel.DataAnnotations.Schema;
namespace last_dance.Models

{

    public class Offer
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }

        public int TextbookId { get; set; }

        public string BuyerId { get; set; }

        public Textbook Textbook { get; set; }

        public ApplicationUser Buyer {  get; set; }

        public bool IsAccepted { get; set; } = false;

   
    }

}