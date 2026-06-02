using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class PaymentRequestResultDto
    {
        public bool IsSuccess { get; set; }

        public string Authority { get; set; } = null!;

        public string PaymentUrl { get; set; } = null!;

        public string? ErrorMessage { get; set; }
    }
}
