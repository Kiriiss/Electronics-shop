using electronics_store.Data;
using electronics_store.Models;
using electronics_store.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using electronics_store.Auth;
using Microsoft.AspNetCore.Authorization;

namespace electronics_store.Controllers
{

    [ApiController]
    [Route("[controller]")]

    public class AuthenticateController : ControllerBase
    {

        public readonly ApplicationDbContext _dbContext;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<User> _signInManager;
        public AuthenticateController(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext dbContext,SignInManager<User> signInManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }


        [HttpPut]
        [Route("change_password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChangePassword(HelperTransferModel model)
        {

            string id = model.Info1;
            string newPassword = model.Info2;

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error_1", Message = "The login wasn't found" }); ;
            }
            string token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (result.Succeeded)
            {
                await _dbContext.SaveChangesAsync();
                return Ok(new Response { Status = "Success", Message = "password updated successfully" });
            }
            return StatusCode(StatusCodes.Status500InternalServerError, new Response { Status = "Error_2", Message = "something went wrong" }); ;
        

        }


        [HttpPost]
        [Route("change_username")]
        public async Task<IActionResult> ChangeUsername(HelperTransferModel model)
        {
            string username = model.Info1;
            string id = model.Info2;

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new Response { Status = "Error", Message = "The user wasn't found" }); ;
            }
            user.UserName = username;

            await _dbContext.SaveChangesAsync();

            return Ok(new Response { Status = "Success", Message = "Login successfully updated" });

        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] HelperTransferModel model)
        {

            string username = model.Info1;
            string password = model.Info2;

            var user = await _userManager.FindByNameAsync(username);

            if (user != null)
            {
                bool isConfirmed = await _userManager.IsEmailConfirmedAsync(user);

            }

            var confirmToken3 = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            await _userManager.ConfirmEmailAsync(user, confirmToken3);

            var checkParol = await _userManager.CheckPasswordAsync(user, password);
             var result = await _signInManager.PasswordSignInAsync(username, password, false, lockoutOnFailure: true);
            if (result.Succeeded)
            {
               return Ok(new Response { Status = "Success", Message = "login success " });
            }
            return StatusCode(StatusCodes.Status401Unauthorized, new Response { Status = "Error", Message = "Incorrect data" }); ;
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] HelperTransferModel model)
        {
            var user = new User
            {
                FirstName = model.Info1,
                VatherName = model.Info2,
                LastName = model.Info3,
                Phone = model.Info4,
                Email = model.Info5,
                UserName = model.Info1,
            };
            var result = await _userManager.CreateAsync(user, model.Info6); 
            if (result.Succeeded)
            {   
                var confirmToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                await _userManager.ConfirmEmailAsync(user, confirmToken);
                return Ok(new Response { Status = "Success", Message = "registration success" });
            }
            return StatusCode(StatusCodes.Status400BadRequest, new Response { Status = "Error", Message = result.Errors.FirstOrDefault()?.Description ?? "Registration failed" });
        }

        [HttpGet]
        [Route("isauth")]
        public async Task<IActionResult> IsAuth()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin"); // Если роли настроены
                return Ok(new { isLoggedIn = true, isAdmin });
            }
            return Ok(new { isLoggedIn = false, isAdmin = false });
        }

        [HttpPost]
        [Route("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok(new Response { Status = "Success", Message = "Logout success" });
        }
    }
}
