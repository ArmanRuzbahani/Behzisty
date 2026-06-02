using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class PaymentGatewayAccountDto
    {
        public int PaymentGatewayAccountID { get; set; }

        public int ParticipationProvinceOptionID { get; set; }

        public int PaymentGatewayProviderID { get; set; }

        public string GatewayConfigJson { get; set; } = null!;

        public string CallbackUrl { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}
