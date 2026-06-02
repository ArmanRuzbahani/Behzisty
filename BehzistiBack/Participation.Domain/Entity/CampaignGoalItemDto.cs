using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class CampaignGoalItemDto
    {
        public int? CampaignGoalItemId { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}
