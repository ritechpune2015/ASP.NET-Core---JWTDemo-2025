using System.ComponentModel.DataAnnotations;

namespace JWTDemo_2025.Dtos
{
	public class LoginDto
	{
		[Required(ErrorMessage ="Email ID Required")]
		[EmailAddress(ErrorMessage ="Invalid Email ID")]
		public string EmailID { get; set; }
		[Required(ErrorMessage ="Password Required")]
		public string Password { get; set; }
	}
}
