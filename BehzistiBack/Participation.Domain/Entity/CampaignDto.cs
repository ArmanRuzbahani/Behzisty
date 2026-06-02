using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public  class CampaignDto
    {
        public int? CampaignId { get; set; }

        public string Title { get; set; } = string.Empty;

        public byte Scope { get; set; }

        public int? ProvinceId { get; set; }

        public List<int> ParticipationProvinceOptionId { get; set; } = new();

        public int MeasurementId { get; set; }

        public bool IsActive { get; set; }

        public DateTime StartAt { get; set; }

        public DateTime? EndAt { get; set; }

        public string? Description { get; set; }

        public List<CampaignGoalDto> Goals { get; set; } = new();

        public List<FileDto> Files { get; set; } = new();

        public DateTime CreatedAt { get; set; }

        public ContributionBaseDto? ContributionBase { get; set; }
    }
}
