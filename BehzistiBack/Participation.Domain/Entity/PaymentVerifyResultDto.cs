using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class PaymentVerifyResultDto
    {
        public bool IsSuccess { get; set; }

        public string? RefId { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
