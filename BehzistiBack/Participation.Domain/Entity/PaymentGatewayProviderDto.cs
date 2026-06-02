using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class PaymentGatewayProviderDto
    {
        public int PaymentGatewayProviderID { get; set; }

        public string ProviderName { get; set; } = null!;

        public string PaymentUrl { get; set; } = null!;

        public string VerifyUrl { get; set; } = null!;

        public string ReverseUrl { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}
