namespace electronics_store.Models
{
    public class Category
    {
        public string Id {  get; set; }
        public string name {  get; set; }
        public string description { get; set; }
        public List<Product> products { get; set; }
    }
}
