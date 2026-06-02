using System;

namespace domain.Dtos
{
	public class LegalProfileDto
	{
		public int Id { get; set; }
		public int DonorId { get; set; }
		public int UserId { get; set; }
		public string AgentNationalCode { get; set; } = null!;
		public string? Skills { get; set; }
		public string? AgentFirstName { get; set; }
		public string? AgentLastName { get; set; }
		public DateTime AgentBirthDate { get; set; }
		public string CompanyNationalId { get; set; } = null!;
		public string? CompanyActivityField { get; set; }
		public string CompanyName { get; set; } = null!;
		public string? CompanyEmail { get; set; }
		public string? PostalCode { get; set; }
		public int ProvinceId { get; set; }
		public int CityId { get; set; }
		public string? Address { get; set; }
		public string? AddressDetails { get; set; }
	}
}