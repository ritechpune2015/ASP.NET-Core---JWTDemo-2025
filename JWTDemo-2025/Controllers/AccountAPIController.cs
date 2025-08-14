using JWTDemo_2025.Dtos;
using JWTDemo_2025.Models;
using JWTDemo_2025.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JWTDemo_2025.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AccountAPIController : ControllerBase
	{
		UserManager<User> _userManager;
		SignInManager<User> _signInManager;
		ITokenService _tokenService;
		public AccountAPIController(UserManager<User> userManager, SignInManager<User> signInManager,ITokenService tokenService)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_tokenService = tokenService;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody]RegisterDto rec)
		{
			if (ModelState.IsValid)
			{
				var newuser = new User()
				{
					 FirstName=rec.FirstName,
					 LastName=rec.LastName,
					 Email=rec.EmailID,
					 Address=rec.Address,
					 MobileNo=rec.MobileNo,
					 UserName=rec.EmailID
				};

				var result = await this._userManager.CreateAsync(newuser, rec.Password);
				if (result.Succeeded)
				{
					return Ok("User Created");
				}
				else {
					List<string> errors = new List<string>();
					foreach (var error in result.Errors)
					{
						errors.Add(error.Description);
					}

					return BadRequest(errors);
				}
			}
			return BadRequest(ModelState);
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login(LoginDto rec)
		{
			LoginResultDto result = new LoginResultDto();
			if (ModelState.IsValid)
			{
				var user=await this._userManager.FindByNameAsync(rec.EmailID);
				if (user == null)
				{ 
				 result.IsSuccess= false;
			     result.Messsage = "Invalid Email Id or Password!";
			     return Unauthorized(result);
				}

				var res = await this._signInManager.CheckPasswordSignInAsync(user, rec.Password, false);
				if (!res.Succeeded)
				{
					result.IsSuccess = false;
					result.Messsage = "Invalid Email ID or Password!";
					return Unauthorized(result);
				}
				else
				{
					result.IsSuccess = true;
					result.FirstName = user.FirstName;
					result.Token = this._tokenService.GetToken(user);
					return Ok(result);
				}
			}
			return BadRequest(ModelState);
		}
	}
}
