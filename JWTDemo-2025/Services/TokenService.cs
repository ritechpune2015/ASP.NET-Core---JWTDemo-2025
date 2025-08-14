using JWTDemo_2025.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWTDemo_2025.Services
{
	public class TokenService : ITokenService
	{
		IConfiguration _config;
		public TokenService(IConfiguration config)
		{
			this._config = config;
		}

		public string GetToken(User rec)
		{
			//claims
			var claims=new List<Claim>();
			claims.Add(new Claim(JwtRegisteredClaimNames.Name, rec.FirstName));
			claims.Add(new Claim(JwtRegisteredClaimNames.Email, rec.Email));

			var key = Encoding.UTF8.GetBytes(this._config["JWT:key"]);
			var secret = new SymmetricSecurityKey(key);
			var cred = new SigningCredentials(secret,SecurityAlgorithms.HmacSha512);

			var token = new JwtSecurityToken(
				 issuer: this._config["JWT:issuer"],
				 audience: this._config["JWT:audience"],
				 claims: claims,
				 expires:DateTime.Now.AddMinutes(10),
				 signingCredentials:cred
				);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
