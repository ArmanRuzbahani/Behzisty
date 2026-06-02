using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class RealDonorProfileTbl
{
	public int RdonorId { get; set; }

	public int DonorId { get; set; }

	public int UserID { get; set; }  // اضافه شد

	public string? FirstName { get; set; }

	public string? Skills { get; set; }

	public string? LastName { get; set; }

	public string NationalCode { get; set; } = null!;

	public string BirthDate { get; set; } = null!;

	public bool? Gender { get; set; }

	public string? Email { get; set; }

	public int ProvinceId { get; set; }

	public int CityId { get; set; }

	public string? PostalCode { get; set; }

	public string? Address { get; set; }

	public string? AddressDetails { get; set; }

	public int? DegreeId { get; set; }

	public int? VolunteerJobId { get; set; }

	public DateTime CreatedAt { get; set; }

	public DateTime UpdatedAt { get; set; }

	public virtual DonorBaseTbl Donor { get; set; } = null!;
}