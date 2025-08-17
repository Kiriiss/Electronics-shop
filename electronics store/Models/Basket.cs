namespace electronics_store.Models
{
    public class Basket
    {
        public string BasketId { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public List<BasketItem> BasketItems { get; set; }
    }
}
