namespace MyAuthApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string Product { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}