using electronics_store.Data;
using Microsoft.AspNetCore.Identity;
using electronics_store.Models;
using Microsoft.EntityFrameworkCore;
using electronics_store.Controllers;
using electronics_store.Interfaces;

namespace electronics_store.Models.Seeding
{
    public class Seed
    {

        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IProductRepository _productRepository;
        public Seed(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext dbContext, IProductRepository productRepository)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _productRepository = productRepository;
        }
        public  async void Initialize()
        {
            if (!_dbContext.Increments.Any())
            {
                var nInc = new Increments
                {
                    Id = "1"
                };
                _dbContext.Increments.Add(nInc);
                await _dbContext.SaveChangesAsync();
            }



            // Create roles if not already role with that name exists
            string[] roles = new string[] { "Admin", "User" };
            foreach (string role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }

            }

            if (!_dbContext.Users.Any())
            {

                User admin = new User()
                {
                    FirstName = "Vlad",
                    VatherName = "-",
                    LastName = "Kiris",
                    UserName = "Kiris",
                    Email = "vlad123123v@yandex.ru",
                    Phone = "89918076622",
                };


                var result = await _userManager.CreateAsync(
                        admin,
                        "12345Vv");


                await _dbContext.SaveChangesAsync();


                // Ensure admin privileges
                await _userManager.AddToRoleAsync(admin, "Admin");

                var confirmToken3 = await _userManager.GenerateEmailConfirmationTokenAsync(admin);
                await _userManager.ConfirmEmailAsync(admin, confirmToken3);

                await _dbContext.SaveChangesAsync();

            }
        }
           
    }
}
