using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class PaymentResponseDto
    {
        public int PaymentID { get; set; }

        public string Authority { get; set; } = null!;

        public string PaymentUrl { get; set; } = null!;
    }
}
