using System;
using System.Collections.Generic;

namespace Infrastructure.Entities
{
	public partial class LegalProfileSkill
	{
		public int id { get; set; }
		public int ldonor_id { get; set; }
		public int skill_id { get; set; }
		public DateTime created_at { get; set; }

		// Navigation properties
		public virtual LegalDonorProfileTbl LegalDonorProfile { get; set; } = null!;
	}
}