using Participation.Application.Contracts;
using Participation.Application.Services.PaymentGateway;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Services
{
    public class PaymentGatewayFactory: IPaymentGatewayFactory
    {
        public IPaymentGatewayService GetGatewayService(
            string providerName)
        {
            return providerName switch
            {
                "Mellat" =>
                    new MellatGatewayService(),

                _ =>
                    throw new Exception(
                        "Provider not supported")
            };
        }
    }
}
    