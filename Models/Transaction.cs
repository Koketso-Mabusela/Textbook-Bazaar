namespace last_dance.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int OfferId { get; set; }

        public  Offer Offer { get; set; }
        public bool IsCompleted { get; set; } = false;
    }
}
