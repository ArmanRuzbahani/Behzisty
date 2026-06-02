using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IPaymentGatewayFactory
    {
        IPaymentGatewayService GetGatewayService(string providerName);
    }
}
