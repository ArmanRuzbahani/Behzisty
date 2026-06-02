using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DonorBaseTbl
{
	public int DonorId { get; set; }

	public bool DonorType { get; set; }

	public bool ProfileStatus { get; set; }

	public DateTime CreatedAt { get; set; }

	public DateTime UpdatedAt { get; set; }

	public DateTime? CompletedAt { get; set; }

	public virtual ICollection<LegalDonorProfileTbl> LegalDonorProfileTbls { get; set; } = new List<LegalDonorProfileTbl>();

	public virtual ICollection<RealDonorProfileTbl> RealDonorProfileTbls { get; set; } = new List<RealDonorProfileTbl>();
}
