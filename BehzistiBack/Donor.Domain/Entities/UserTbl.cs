using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities
{
	public class UserTbl
	{
		[Key]
		[Column("UserId")]
		public int UserId { get; set; }

		[Column("Mobile")]
		[MaxLength(11)]
		public string Mobile { get; set; } = null!;

		[Column("UserType")]
		public bool UserType { get; set; }

		[Column("DonorType")]
		public bool? DonorType { get; set; }

		[Column("OrganizationId")]
		public int? OrganizationId { get; set; }

		[Column("IsActive")]
		public bool IsActive { get; set; }

		[Column("CreatedAtUtc")]
		public DateTime CreatedAtUtc { get; set; }

		[Column("UpdatedAtUtc")]
		public DateTime UpdatedAtUtc { get; set; }

		[Column("PasswordHash")]
		public byte[] PasswordHash { get; set; } = null!;

		[Column("PasswordSalt")]
		public byte[] PasswordSalt { get; set; } = null!;

		[Column("PasswordSetAtUtc")]
		public DateTime PasswordSetAtUtc { get; set; }

		[Column("UserRoleId")]
		public int UserRoleId { get; set; }

	}
}
