using Microsoft.AspNetCore.Identity;

namespace electronics_store.Models
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; }

        public string VatherName { get; set; }

        public string LastName { get; set; }

        public String Phone { get; set; }
        public string? BasketId { get; set; }
        public Basket? Basket{ get; set; }

    }
}
