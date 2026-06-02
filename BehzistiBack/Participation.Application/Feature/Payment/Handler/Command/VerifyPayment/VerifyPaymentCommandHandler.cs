using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Payment.Request.Command.VerifyPayment;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using Participation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Payment.Handler.Command.VerifyPayment
{
    public class VerifyPaymentCommandHandler(
        IPaymentRepository _paymentRepository,
        IContributionBaseRepository _contributionBaseRepository,
        IContributionService _contributionService,
        IPaymentGatewayFactory _gatewayFactory,
        ParticipationDbContext _context,
        ILogger<VerifyPaymentCommandHandler> _logger
        ) : IRequestHandler<VerifyPaymentCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(VerifyPaymentCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();

            var paymentAttempt = await _paymentRepository.GetPaymentByAuthority(request.Authority);


            if (paymentAttempt == null)
            {
                response.Success = false;
                response.Message = "تراکنش یافت نشد.";
                return response;
            }

            //بررسی Idempotency(جلوگیری از Verify مجدد)
            if (paymentAttempt.Status == (byte)PaymentAttemptStatus.Verified)
            {
                response.Success = true;
                response.Message = "این پرداخت قبلاً تأیید شده است.";
                response.Id = paymentAttempt.PaymentID;
                return response;
            }

            if (paymentAttempt.Status == (byte)PaymentAttemptStatus.Failed)
            {
                response.Success = false;
                response.Message = "این تراکنش قبلاً ناموفق بوده است.";
                return response;
            }

            var contribution = await _contributionBaseRepository.GetContributionById(paymentAttempt.ContributionBaseID);

            if (contribution == null)
            {
                response.Success = false;
                response.Message = "مشارکت یافت نشد.";

                return response;
            }

            var gatewayAccount = await _context.PaymentGatewayAccountTbls
                    .Include(x => x.PaymentGatewayProvider)
                    .FirstOrDefaultAsync(x => x.ParticipationProvinceOptionID ==
                        contribution.ParticipationProvinceOptionID && x.IsActive, cancellationToken);

            if (gatewayAccount == null)
            {
                response.Success = false;
                response.Message ="درگاه پرداخت یافت نشد.";
                return response;
            }

            var gatewayService = _gatewayFactory.GetGatewayService(gatewayAccount.PaymentGatewayProvider.ProviderName);

            //درخواست به بانک برای دریافت تاییدیه پرداخت
            var verifyResult = await gatewayService.VerifyPayment(paymentAttempt, gatewayAccount);

            if (verifyResult.IsSuccess)
            {
                paymentAttempt.Status = (byte)PaymentAttemptStatus.Verified;

                paymentAttempt.VerifiedAt = DateTime.Now;

                await _paymentRepository.UpdatePaymentAttempt(paymentAttempt);

                contribution.Status = (byte)ContributionStatus.Accept;

                contribution.PaidAt = DateTime.Now;

                contribution.CreditedDate = DateTime.Now;

                contribution.UpdatedAt = DateTime.Now;

                await _contributionService.FinalizeReceiptContributionAsync(contribution);//شماره رسید

                response.Success = true;

                response.Id =paymentAttempt.PaymentID;

                response.Message = "پرداخت با موفقیت تایید شد.";

                _logger.LogInformation("Payment {PaymentId} verified successfully.",paymentAttempt.PaymentID);

                return response;
            }
            
            paymentAttempt.Status = (byte)PaymentAttemptStatus.Failed;

            paymentAttempt.UpdatedAt = DateTime.Now;

            await _paymentRepository.UpdatePaymentAttempt(paymentAttempt);

            contribution.Status = (byte)ContributionStatus.PendingPayment;
           
                

            response.Success = false;
            response.Message = "پرداخت ناموفق.";
            _logger.LogWarning("Payment failed: ID={PaymentId}",paymentAttempt.PaymentID);
            
            return response;
        }
    }
}
