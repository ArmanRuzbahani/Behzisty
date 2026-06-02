using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class CreateContributionDto
    {
        public int? UserId { get; set; }
        public int? CampaignId { get; set; }

        public int? CampaignGoalId { get; set; }

        public int? ContributionInputId { get; set; }

        public int? CashTypeId { get; set; }

        public int? Amount { get; set; }

        public DateTime? ReciveDate { get; set; }

        public int? ContributionPurposeId { get; set; }

        public DateTime? CreditedDate { get; set; }

        public string? ReceiptNumber { get; set; }

        public int? ProvinceID { get; set; }

        public int? CityID { get; set; }

        public int? CenterID { get; set; }
    }
}
