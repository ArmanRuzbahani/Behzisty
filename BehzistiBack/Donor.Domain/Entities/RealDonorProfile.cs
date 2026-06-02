using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities
{
	public class RealDonorProfile
	{
		public int Id { get; private set; }
		public int DonorId { get; private set; }
		public string FirstName { get; private set; }
		public string LastName { get; private set; }
		public string NationalCode { get; private set; }
		public DateTime BirthDate { get; private set; }
		public bool? Gender { get; private set; }
		public string? Email { get; private set; }
		public int ProvinceId { get; private set; }
		public int CityId { get; private set; }
		public string? PostalCode { get; private set; }
		public string? Address { get; private set; }
		public string? AddressDetails { get; private set; }
		public int? DegreeId { get; private set; }
		public int? VolunteerJobId { get; private set; }
		public DateTime CreatedAt { get; private set; }
		public DateTime UpdatedAt { get; private set; }
		public DonorBase Donor { get; private set; }


	}
}
