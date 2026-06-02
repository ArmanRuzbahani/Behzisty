using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class USSDDto
    {
        public int UssdID { get; set; }

        public int ContributionBaseID { get; set; }

        public DateTime EndDate { get; set; }

        public bool AnonymousDonor { get; set; }

        [StringLength(10)]
        public string? DonorNationalCode { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ContributionBaseDto? ContributionBase { get; set; }
    }
}
