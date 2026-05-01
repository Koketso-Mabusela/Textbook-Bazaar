namespace last_dance.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int Rating { get; set; }
        public string Comment { get; set; }

        public string ReviewerId { get; set; }
        public string ReviewedUserId { get; set; }
    }
}