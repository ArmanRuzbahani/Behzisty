using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class USSDPaymentMethodDto
    {
        public int UssdPaymentMethodID { get; set; }
        public string Description { get; set; } = null!;
    }
}
