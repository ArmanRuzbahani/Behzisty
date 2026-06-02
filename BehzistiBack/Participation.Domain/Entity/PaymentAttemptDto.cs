using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class PaymentAttemptDto
    {
        public int PaymentID { get; set; }

        public int ContributionBaseID { get; set; }

        public string Authority { get; set; } = string.Empty;

        public string? GatewayRefId { get; set; }

        public byte Status { get; set; }

        public DateTime RequestedAt { get; set; }

        public DateTime? VerifiedAt { get; set; }
    }
}
