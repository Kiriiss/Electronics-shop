namespace electronics_store.Models
{
    public class BasketItem
    {
        public string BaskedItemId { get; set; }
        public string ProductId { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public string BasketId { get; set; }
        public Basket Basket { get; set; }
    }
}
