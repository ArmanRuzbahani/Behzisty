using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class USSDPaymentDto
    {
        public int UssdPaymentID { get; set; }

        public int UssdID { get; set; }

        public int UssdPaymentMethodID { get; set; }

    }
}
