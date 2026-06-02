using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class CreatePaymentRequestDto
    {
        public int ContributionBaseID { get; set; }

        public int ParticipationProvinceOptionID { get; set; }

        public long Amount { get; set; }

        public bool AnonymousDonor { get; set; }

        public string? DonorNationalCode { get; set; }
    }
}
