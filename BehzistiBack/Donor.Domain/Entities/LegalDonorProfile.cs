using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities
{
	public class LegalDonorProfile
	{
		public int Id { get; private set; }
		public int DonorId { get; private set; }
		public string AgentNationalCode { get; private set; }
		public string? AgentFirstName { get; private set; }
		public string? AgentLastName { get; private set; }
		public string AgentBirthDate { get; private set; }
		public string CompanyName { get; private set; }
		public string? CompanyActivityField { get; private set; }
		public string CompanyNationalId { get; private set; }
		public string? CompanyEmail { get; private set; }
		public int ProvinceId { get; private set; }
		public int CityId { get; private set; }
		public DateTime CreatedAt { get; set; }
		public DateTime UpdateAt { get; set; }
		public string AgentPhone { get; private set; }
		public string? PostalCode { get; private set; }
		public string? Address { get; private set; }
		public string? AddressDetails { get; private set; }
		public DonorBase Donor { get; set; }

	}
}
