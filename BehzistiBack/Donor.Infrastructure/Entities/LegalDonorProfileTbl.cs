using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class LegalDonorProfileTbl
{
	public int LdonorId { get; set; }

	public string? Skills { get; set; }

	public int DonorId { get; set; }

	public string AgentNationalCode { get; set; } = null!;

	public string? AgentFirstName { get; set; }

	public string? AgentLastName { get; set; }

	public string AgentBirthDate { get; set; } = null!;

	public bool? AgentGender { get; set; }

	public string CompanyName { get; set; } = null!;

	public string? CompanyActivityField { get; set; }

	public string CompanyNationalId { get; set; } = null!;

	public string? CompanyEmail { get; set; }

	public int ProvinceId { get; set; }

	public int CityId { get; set; }

	public string? PostalCode { get; set; }

	public string? Address { get; set; }

	public string? AddressDetails { get; set; }

	public DateTime CreatedAt { get; set; }

	public DateTime UpdateAt { get; set; }

	public virtual DonorBaseTbl Donor { get; set; } = null!;
}