using System;
using System.Collections.Generic;

namespace domain.Dtos
{
	public class RealDonorProfileDto
	{
		public int Id { get; set; }
		public int DonorId { get; set; }
		public int UserId { get; set; }
		public string? FirstName { get; set; }
		public string? LastName { get; set; }
		public string NationalCode { get; set; } = null!;
		public DateTime BirthDate { get; set; }
		public bool? Gender { get; set; }
		public string? Skills { get; set; }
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
	}
}