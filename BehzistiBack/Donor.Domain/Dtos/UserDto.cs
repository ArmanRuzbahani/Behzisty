using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Dtos
{
	public class UserDto
	{
		public int UserId { get; set; }
		public string Mobile { get; set; } = null!;
		public bool UserType { get; set; }
		public bool? DonorType { get; set; }
		public int? OrganizationId { get; set; }
		public bool IsActive { get; set; }
		public DateTime CreatedAtUtc { get; set; }
		public DateTime UpdatedAtUtc { get; set; }
		public int UserRoleId { get; set; }
	}
}
