using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ASPDOTNETCore
{
	public class User
	{

		[Required]
		public int Id { get; set; }
		[Required]
		public string FName { get; set; }
		[Required]
		public string LName { get; set; }
		[Required]
		public string Email { get; set; }
		[Required]
		public string MyProperty { get; set; }
		[Required]
		public string Password { get; set; }
		[Required]
		public int Phone { get; set; }
		[Required]
		public string Bio { get; set; }
		
	}
}
