using Participation.Domain.Entity;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IPaymentGatewayService
    {
        Task<PaymentRequestResultDto> CreatePayment(ContributionBaseTbl contribution, PaymentGatewayAccountTbl gatewayAccount);

        Task<PaymentVerifyResultDto> VerifyPayment(PaymentAttemptTbl paymentAttempt,PaymentGatewayAccountTbl gatewayAccount);
    }
}
