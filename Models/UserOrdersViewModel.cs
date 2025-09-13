namespace PaupProject.Models
{
    public class UserOrdersViewModel
    {
        public string Username { get; set; }
        public List<OrderItem> Orders { get; set; } = new();
    }
}
