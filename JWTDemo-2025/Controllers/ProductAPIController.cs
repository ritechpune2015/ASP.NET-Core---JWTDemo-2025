using JWTDemo_2025.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWTDemo_2025.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class ProductAPIController : ControllerBase
	{

		CompanyContext cc;
		public ProductAPIController(CompanyContext cc)
		{
			this.cc = cc;
		}

		[HttpGet]
		public IActionResult GetProducts()
		{
			return Ok(this.cc.Products.ToList());
		}
	}
}
