using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities
{
	public class DonorBase
	{
		public int Id { get; private set; }
		public bool DonorType { get; private set; }
		public bool ProfileStatus { get; private set; }
		public DateTime CreatedAt { get; private set; }
		public DateTime UpdatedAt { get; private set; }
		public DateTime? CompletedAt { get; private set; }
		public List<RealDonorProfile> RealProfile { get; set; }
		public List<LegalDonorProfile> LegalProfile { get; set; }

	}
}
