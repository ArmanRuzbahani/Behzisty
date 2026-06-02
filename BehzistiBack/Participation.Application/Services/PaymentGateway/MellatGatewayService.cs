using Participation.Application.Contracts;
using Participation.Domain.Entity;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Services.PaymentGateway
{
    public class MellatGatewayService : IPaymentGatewayService
    {
        public async Task<PaymentRequestResultDto> CreatePayment(ContributionBaseTbl contribution, PaymentGatewayAccountTbl gatewayAccount)
        {
            // فعلاً فیک

            var authority = Guid.NewGuid().ToString("N");

            return await Task.FromResult(
                new PaymentRequestResultDto
                {
                    IsSuccess = true,

                    Authority = authority,

                    PaymentUrl = $"https://fake-bank.ir/pay/{authority}"
                });
        }

        public async Task<PaymentVerifyResultDto> VerifyPayment(PaymentAttemptTbl paymentAttempt, PaymentGatewayAccountTbl gatewayAccount)
        {
            // فعلاً فیک

            return await Task.FromResult(
                new PaymentVerifyResultDto
                {
                    IsSuccess = true,

                    RefId = Guid.NewGuid().ToString("N")
                });
        }
    }
}

