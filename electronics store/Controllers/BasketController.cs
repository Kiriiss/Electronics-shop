using electronics_store.Auth;
using electronics_store.Data;
using electronics_store.Interfaces;
using electronics_store.Models;
using electronics_store.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace electronics_store.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BasketController : ControllerBase
    {

        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public BasketController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpPost]
        [Route("createBasket")]
        public async Task<IActionResult> CreateBasket(HelperTransferModel model)
        {
            string userId = model.Info1;
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid user Id" });
            }

            var increments = _dbContext.Increments.First();
            increments.incBasket += 1;
            int newBasketId = increments.incBasket;
            
            if(user.Basket != null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_2", Message = "Basket alredy exists" });
            }

            Basket newBasket = new Basket()
            {
                BasketId = newBasketId.ToString(),
                User = user,
                UserId = user.Id
            };

            await _dbContext.Baskeds.AddAsync(newBasket);
            await _dbContext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = "successful created basket" });
        }


        [HttpPost]
        [Route("addItemToBasket")]
        public async Task<IActionResult> AddItemToBasket(HelperTransferModel model)
        {
            string basketId = model.Info1;
            string productId = model.Info2;
            int quantity = model.Number1;

            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "invalid product id" });
            }

            var basket = await _dbContext.Baskeds
                .Include(b=>b.BasketItems)
                .FirstOrDefaultAsync(p => p.BasketId == basketId);

            if (basket == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_2", Message = "invalid basket id" });
            }

            var increments = _dbContext.Increments.First();
            increments.incBasketItem += 1;
            int newBasketId = increments.incBasketItem;


            BasketItem basketItem = new BasketItem
            {
                BaskedItemId = newBasketId.ToString(),
                ProductId = productId,
                Product = product,
                Quantity = quantity,
            };
            basket.BasketItems.Add(basketItem);

            await _dbContext.SaveChangesAsync();
            return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = "product added to basket suessfully" });
        }

        [HttpPost]
        [Route("deleteItemFormBasket")]
        public async Task<IActionResult> DeleteItemFormBasket(HelperTransferModel model)
        {

            string itemId = model.Info1;
            string basketId = model.Info2;

            var basket = await _dbContext.Baskeds
                .Include(b => b.BasketItems)
                .FirstOrDefaultAsync(p => p.BasketId == basketId);

            if (basket == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid basket Id" });
            }
            var itemToBasket = basket.BasketItems.FirstOrDefault(bi=>bi.BaskedItemId == itemId);

            if(itemToBasket == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_2", Message = "Invalid item to basket Id" });
            }
            basket.BasketItems.Remove(itemToBasket);
            await _dbContext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = "successful deleted item to basket" });
        }

        [HttpPost]
        [Route("changeCountItmToBasket")]
        public async Task<IActionResult> ChangQquantityItmToBasket(HelperTransferModel model)
        {

            string itemId = model.Info1;
            string basketId = model.Info2;
            int quantity = model.Number1;

            var basket = await _dbContext.Baskeds
                .Include(b => b.BasketItems)
                .FirstOrDefaultAsync(p => p.BasketId == basketId);

            if (basket == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_1", Message = "Invalid basket Id" });
            }
            var itemToBasket = basket.BasketItems.FirstOrDefault(bi => bi.BaskedItemId == itemId);

            if (itemToBasket == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error_2", Message = "Invalid item to basket Id" });
            }
            itemToBasket.Quantity = quantity;
            await _dbContext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, new Response { Status = "Success", Message = "successful updated quantity to basket" });
        }
    }
}
