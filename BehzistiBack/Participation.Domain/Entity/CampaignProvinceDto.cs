using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public sealed class CampaignProvinceDto
    {
        public int? CampaignProvinceId { get; set; }  
        public int CampaignId { get; set; }
        public int ParticipationProvinceOptionId { get; set; }
    }
}
