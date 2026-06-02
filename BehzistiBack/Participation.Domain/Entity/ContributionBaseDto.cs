using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class ContributionBaseDto
    {
        public int ContributionBaseID { get; set; }

        public int UserID { get; set; }

        public int ContributionInputID { get; set; }

        public int CashTypeID { get; set; }

        public int? CampaignId { get; set; }

        public int? CampaignGoalId { get; set; }

        public int? ParticipationProvinceOptionID { get; set; }

        public int Amount { get; set; }

        public DateTime ReciveDate { get; set; }

        public int? ContributionPurposeID { get; set; }

        public DateTime? CreditedDate { get; set; }

        public string? ReceiptNumber { get; set; }
        public int? ProvinceID { get; set; }

        public int? CityID { get; set; }

        public int? CenterID { get; set; }

        public byte Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? PaidAt { get; set; }
    }
}
