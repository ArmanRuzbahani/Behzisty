using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class CashDto
    {
        public int CashID { get; set; }

        public int ContributionBaseID { get; set; }

        public bool AnonymousDonor { get; set; }

        public string? DonorNationalCode { get; set; }

        public ContributionBaseDto? ContributionBase { get; set; }
    }
}
