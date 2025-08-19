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

        public Seed(UserManager<User> userManager, RoleManager<IdentityRole> roleManager,
                    ApplicationDbContext dbContext, IProductRepository productRepository)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

        public async Task Initialize()
        {
            // Применяем миграции, чтобы убедиться, что база данных создана
            await _dbContext.Database.MigrateAsync();

            // Сидирование Increments
            if (!_dbContext.Increments.Any())
            {
                var nInc = new Increments
                {
                    Id = "1"
                };
                _dbContext.Increments.Add(nInc);
            }


            // Создание ролей
            string[] roles = new string[] { "Admin", "User" };
            foreach (string role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            var adminUser = await _userManager.GetUsersInRoleAsync("Admin");
            // Создание администратора
            if (!adminUser.Any())
            {
                var admin = new User
                {
                    FirstName = "Vlad",
                    VatherName = "-",
                    LastName = "Kiris",
                    UserName = "Kiris",
                    Email = "vlad123123v@yandex.ru",
                    Phone = "89918076622"
                };

                var result = await _userManager.CreateAsync(admin, "12345Vv!");
                if (!result.Succeeded)
                {
                    throw new Exception($"Ошибка создания администратора: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }

                await _userManager.AddToRoleAsync(admin, "Admin");
                var confirmToken = await _userManager.GenerateEmailConfirmationTokenAsync(admin);
                await _userManager.ConfirmEmailAsync(admin, confirmToken);
            }

            // Сохраняем все изменения в базе данных
            await _dbContext.SaveChangesAsync();
        }
    }
}