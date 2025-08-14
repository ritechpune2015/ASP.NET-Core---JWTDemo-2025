using System.ComponentModel.DataAnnotations;

namespace JWTDemo_2025.Dtos
{
	public class RegisterDto
	{
		[Required(ErrorMessage ="First Name Required")]
		public string FirstName { get; set; }
		[Required(ErrorMessage = "Last Name Required")]
		public string LastName { get; set; }
		public string Address { get; set; }
		public string MobileNo { get; set; }
		public string EmailID { get; set; }
		public string Password { get; set; }
	}
}
