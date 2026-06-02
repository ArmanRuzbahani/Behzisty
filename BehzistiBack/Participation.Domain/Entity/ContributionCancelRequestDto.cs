using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class ContributionCancelRequestDto
    {
        public int CancelRequestID { get; set; }

        public int ContributionBaseID { get; set; }

        public int UserID { get; set; }

        public int? CurrentRoleID { get; set; }

        public byte? Status { get; set; }

        public string? RequestDescription { get; set; }

        public int? CancelReasonID { get; set; }

        public string? RejectDescription { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? FinalizedAt { get; set; }

        public List<FileDto>? Files { get; set; }

        public List<ContributionCancelHistoryDto>?Histories { get; set; }
    }
}
