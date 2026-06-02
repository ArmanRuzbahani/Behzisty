using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public sealed class CampaignGoalDto
    {
        public int? CampaignGoalId { get; set; }
        public int CampaignId { get; set; }
        public int CampaignGoalTypeId { get; set; }
        public string? Title { get; set; }
        public int? CampaignGoalItemId { get; set; }
        public int? RequiredCount { get; set; }
        public long? RequiredAmount { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
