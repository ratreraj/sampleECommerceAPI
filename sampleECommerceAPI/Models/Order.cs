namespace sampleECommerceAPI.Models
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public List<CartItem> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
