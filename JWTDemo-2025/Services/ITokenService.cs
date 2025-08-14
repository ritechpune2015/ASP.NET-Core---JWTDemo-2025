using JWTDemo_2025.Models;

namespace JWTDemo_2025.Services
{
	public interface ITokenService
	{
		string GetToken(User rec);
	}
}
