using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class RealDonorTbl
{
	public int RealId { get; set; }

	public int UserId { get; set; }

	public string NationalCode { get; set; } = null!;

	public string BirthDate { get; set; } = null!;

	public DateTime CreatedAtUtc { get; set; }

	public DateTime UpdatedAtUtc { get; set; }
}
