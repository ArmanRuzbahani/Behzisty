using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Payment.Request.Command.CreatePayment;
using Participation.Application.Feature.Payment.Validator;
using Participation.Application.Responses;
using Participation.Application.Services;
using Participation.Domain.DbContext;
using Participation.Domain.Entity;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Participation.Application.Feature.Payment.Handler.Command.CreatePaymen
{
    public class CreatePaymentCommandHandler(IPaymentRepository _paymentRepository, IContributionService _contributionService,
        IContributionBaseRepository _contributionBaseRepository, IMapper _mapper, IPaymentGatewayFactory _gatewayFactory,
        ILogger<CreatePaymentCommandHandler> _logger, ParticipationDbContext _context) : IRequestHandler<CreatePaymentCommand, BaseCommandResponse>
    {

        public async Task<BaseCommandResponse> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var validator = new CreatePaymentCommandValidator();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                response.Success = false;
                response.Message =validationResult.Errors.First().ErrorMessage;
                return response;
            }

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                // create contribution
                var contribution = await _contributionService.CreateAsync(
                        new CreateContributionDto
                        {
                            UserId = request.UserId,
                            CampaignId = request.CampaignId,
                            CampaignGoalId = request.CampaignGoalId,
                            ContributionInputId = request.ContributionInputId,
                            CashTypeId = request.CashTypeId.Value,
                            Amount = request.Amount.Value,
                            ReciveDate = request.ReciveDate.Value,
                            ContributionPurposeId = request.ContributionPurposeId,
                            CreditedDate = request.CreditedDate,
                            ReceiptNumber = request.ReceiptNumber,
                            ProvinceID = request.ParticipationProvinceOptionID,
                            CityID = request.CityID,
                            CenterID = request.CenterID
                        }, cancellationToken);

                if (contribution == null)
                {
                    response.Success = false;
                    response.Message = "خطا در ثبت مشارکت";

                    return response;
                }

                if (contribution.Status != (byte)ContributionStatus.PendingPayment)
                {
                    response.Success = false;
                    response.Message = "این مشارکت قابل پرداخت نیست.";
                    return response;
                }

                // (تشخیص نوع درگاه (ستادی یا استانی
                var gatewayAccount = await _context.PaymentGatewayAccountTbls
                    .Include(x => x.PaymentGatewayProvider).FirstOrDefaultAsync(x =>
                        x.ParticipationProvinceOptionID == contribution.ParticipationProvinceOptionID && x.IsActive,cancellationToken);

                if (gatewayAccount == null)
                {
                    response.Success = false;
                    response.Message = "درگاه پرداخت برای این استان تعریف نشده است.";
                    return response;
                }

                // گزفتن سرویس بانک
                var gatewayService =_gatewayFactory.GetGatewayService(gatewayAccount.PaymentGatewayProvider.ProviderName);

                // درخواست پرداخت
                var paymentResult =await gatewayService.CreatePayment(contribution,gatewayAccount);
                if (!paymentResult.IsSuccess)
                {
                    response.Success = false;
                    response.Message =paymentResult.ErrorMessage;
                    return response;
                }

                // ثبت تراکنش پرداخت
                var paymentEntity = new PaymentAttemptTbl
                    {
                    ContributionBaseID = contribution.ContributionBaseID,
                    PaymentGatewayAccountID = gatewayAccount.PaymentGatewayAccountID,
                    Authority = paymentResult.Authority,
                    Status = (byte)PaymentAttemptStatus.Created,
                    RequestedAt = DateTime.Now,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    AnonymousDonor = false
                };

                var savedPayment = await _paymentRepository.InsertPaymentAttempt(paymentEntity);
                if (savedPayment == null)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    response.Success = false;
                    response.Message = "خطا در ثبت پرداخت";
                    return response;
                }
                contribution.UpdatedAt = DateTime.Now;

                await _contributionBaseRepository.UpdateContribution(contribution);
                await transaction.CommitAsync(cancellationToken);
                response.Success = true;
                response.Id = savedPayment.PaymentID;
                response.Message = "درخواست پرداخت با موفقیت ایجاد شد.";
                response.Message =paymentResult.PaymentUrl;//لینک درگاه پرداخت

                _logger.LogInformation("Payment created successfully. PaymentId={PaymentId}",savedPayment.PaymentID);

                return response;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);

                _logger.LogError(ex, "خطا در ایجاد پرداخت");

                response.Success = false;
                response.Message = "خطای سیستمی در ایجاد پرداخت.";
                return response;
            }
        }
    }
}
