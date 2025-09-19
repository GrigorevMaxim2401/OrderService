namespace OrderService.DataAccess.Models
{
    public class Order
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public decimal Amount { get; set; }
        public required string PaymentStatus { get; set; }
    }
}
