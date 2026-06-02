using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Entities
{
	public partial class UserTbl
	{
		public int UserId { get; set; }

		public string Mobile { get; set; } = null!;

		public bool UserType { get; set; }

		public bool? DonorType { get; set; }

		public int? OrganizationId { get; set; }

		public bool IsActive { get; set; }

		public DateTime CreatedAtUtc { get; set; }

		public DateTime UpdatedAtUtc { get; set; }

		public byte[] PasswordHash { get; set; } = null!;

		public byte[] PasswordSalt { get; set; } = null!;

		public DateTime PasswordSetAtUtc { get; set; }

		public int UserRoleId { get; set; }

	}
}
