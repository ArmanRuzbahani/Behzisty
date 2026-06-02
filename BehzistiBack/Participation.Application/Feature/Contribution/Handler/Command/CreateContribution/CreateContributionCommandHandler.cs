using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Validator;
using Participation.Application.Feature.Contribution.Request.Command.CreateContribution;
using Participation.Application.Feature.Contribution.Validator;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Contribution.Handler.Command.CreateContribution
{
    public class CreateContributionCommandHandler(IContributionBaseRepository _contributionBaseRepository,
        IPaymentRepository _paymentAttemptRepository, IMapper _mapper,
        ILogger<CreateContributionCommandHandler> _logger, ParticipationDbContext _context,
        IHttpContextAccessor _httpContextAccessor //پکیج باید نصب بشه
        ) : IRequestHandler<CreateContributionCommand, BaseCommandResponse>
    {

        private const int PaymentCashTypeId = 9;
        public async Task<BaseCommandResponse> Handle(CreateContributionCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();

            var validator = new CreateContributionCommandValidator();
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                response.Success = false;
                response.Message = "اطلاعات نامعتبر است.";
                response.Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return response;
            }

            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;//دریافت ID کاربر از توگن
            
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int UserId))
            {
                response.Success = false;
                response.Message = "کاربر شناسایی نشد.";
                return response;
            }

            var contributionEntity = _mapper.Map<ContributionBaseTbl>(request);
            contributionEntity.UserID = UserId;
            contributionEntity.CreatedAt = DateTime.Now;
            contributionEntity.UpdatedAt = DateTime.Now;

            //فرض کردیم که بجز درگاه پرداخت بقیه مشارکت ها نیاز به بررسی کارشناس شهرستان دارد.اینو بررسی کن به چه صورتی هست.
            if (request.CashTypeId == PaymentCashTypeId)
            {
                contributionEntity.Status = (byte)ContributionStatus.PendingPayment; 
            }
            else
            {
                contributionEntity.Status = (byte)ContributionStatus.Accept;
            }


            var savedContribution = await _contributionBaseRepository.InsertContribution(contributionEntity);
             
            if (savedContribution == null)
            {
                response.Success = false;
                response.Message = "خطا در ثبت اطلاعات.";
                return response;
            }


            response.Id = savedContribution.ContributionBaseID;
            response.Success = true;
            response.Message = "مشارکت با موفقیت ثبت شد.";

            return response;

        }
    }
}

