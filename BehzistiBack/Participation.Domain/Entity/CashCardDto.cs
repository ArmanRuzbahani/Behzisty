using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class CashCardDto
    {

        public int CashCardID { get; set; }

        public int ContributionBaseID { get; set; }

        public int? SumAmount { get; set; }

        public int? BankID { get; set; }

        public DateTime ExpireDate { get; set; }

        public int CountCard { get; set; }

        public bool AnonymousDonor { get; set; }

        public string? DonorNationalCode { get; set; }

        public ContributionBaseDto? ContributionBase { get; set; }
    }
}
