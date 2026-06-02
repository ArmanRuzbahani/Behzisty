using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class CheckDto
    {
        public int ReceivedCheckID { get; set; }

        public int ContributionBaseID { get; set; }

        public DateTime CheckDate { get; set; }

        public string CheckSeries { get; set; } = null!;

        public DateTime? DepositeDate { get; set; }

        public string? DonorNationalCode { get; set; } = null!;

        public bool AnonymousDonor { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ContributionBaseDto? ContributionBase { get; set; }

        public List<FileDto> Files { get; set; } = new();
    }
}
