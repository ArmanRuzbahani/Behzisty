using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class CreateCampaignGoalDto
    {
        public int CampaignGoalTypeId { get; set; }
        public string Title { get; set; }
        public int? CampaignGoalItemId { get; set; }
        public int? RequiredCount { get; set; }
        public decimal? RequiredAmount { get; set; }
    }
}
