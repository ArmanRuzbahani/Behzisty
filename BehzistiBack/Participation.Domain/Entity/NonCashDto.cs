using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class NonCashDto
    {
        public int NonCashID { get; set; }

        public int ContributionBaseID { get; set; }

        public int MainItemCategoryID { get; set; }

        public int SubItemCategoryID { get; set; }

        public string? ItemName { get; set; }

        public int UnitAmount { get; set; }

        public int? TotalValue { get; set; }

        public bool AnonymousDonor { get; set; }

        public string? DonorNationalCode { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ContributionBaseDto? ContributionBase { get; set; }
    }
}
