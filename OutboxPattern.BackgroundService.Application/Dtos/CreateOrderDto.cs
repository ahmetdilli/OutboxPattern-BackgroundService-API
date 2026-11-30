namespace OutboxPattern.BackgruondService.Application.Dtos
{
    public sealed record CreateOrderDto(
        string ProductName, 
        decimal Price, 
        int Quantity, 
        string CustomerEmail);
}
