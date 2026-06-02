using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class PaymentCancelRequestDto
    {
        public int PaymentCancleRequestID { get; set; }

        public int ContributionBaseID { get; set; }

        public int PaymentID { get; set; }

        public string Description { get; set; } = null!;

        public byte Status { get; set; }

        public int CurrentRoleID { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string? RejectDescription { get; set; }
    }
}
