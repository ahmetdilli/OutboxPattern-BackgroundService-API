namespace OutboxPattern.BackgroundService.Domain.Entities
{
    public sealed class Order
    {
        public Order()
        {
            Id = Guid.CreateVersion7();
        }

        public Guid Id { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string CustomerEmail { get; set; }
    }
}
