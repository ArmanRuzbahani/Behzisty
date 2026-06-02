using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class LegalDonorTbl
{
	public int LegalId { get; set; }

	public int UserId { get; set; }

	public string NationalId { get; set; } = null!;

	public DateTime CreatedAtUtc { get; set; }

	public DateTime UpdatedAtUtc { get; set; }
}
