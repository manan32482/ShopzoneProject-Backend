namespace WebApplication1.Models
{
    public class OrderModel
    {
        public string ?Id { get; set; } // Unique identifier for the order
        public string?UserEmail  { get; set; }
        public string ?ProductImage { get; set; }
        public decimal? Price{ get; set; }
        public decimal ?DeliverCharges { get; set; }
        public DateTime? OrderDate { get; set; }
    }
}
