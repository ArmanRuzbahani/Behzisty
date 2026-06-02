using AutoMapper;
using Microsoft.AspNetCore.Http;
using Participation.Application.Contracts;
using Participation.Application.Feature.Contribution.Request.Command.CreateContribution;
using Participation.Application.Feature.Contribution.Validator;
using Participation.Domain.Entity;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Services
{
    public class ContributionService : IContributionService
    {
        private readonly IContributionBaseRepository _contributionBaseRepository;

        private readonly IMapper _mapper;

        private readonly IHttpContextAccessor _httpContextAccessor;

        private const int PaymentCashTypeId = 9;

        public ContributionService(IContributionBaseRepository contributionBaseRepository, IMapper mapper,IHttpContextAccessor httpContextAccessor)
        {
            _contributionBaseRepository = contributionBaseRepository;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ContributionBaseTbl> CreateAsync(CreateContributionDto dto,CancellationToken cancellationToken)
        {
            var validator = new CreateContributionCommandValidator();

            var validationResult =
                await validator.ValidateAsync(
                    new CreateContributionCommand(
                        dto.CampaignId,
                        dto.CampaignGoalId,
                        dto.ContributionInputId,
                        dto.CashTypeId,
                        dto.Amount,
                        dto.ReciveDate,
                        dto.ContributionPurposeId,
                        dto.CreditedDate,
                        dto.ReceiptNumber,
                        dto.ProvinceID,
                        dto.CityID,
                        dto.CenterID
                    ));

            if (!validationResult.IsValid)
            {
                throw new Exception(validationResult.Errors.First().ErrorMessage);
            }

            int userId;

            var userIdClaim = _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;

            if (!string.IsNullOrEmpty(userIdClaim)
                && int.TryParse(userIdClaim, out int tokenUserId))
            {
                userId = tokenUserId;
            }

            //بعدن ک توی فرانت توکن انداخت این قسمت رو حذف کن
            else if (dto.UserId.HasValue)
            {
                userId = dto.UserId.Value;
            }

            else
            {
                userId = 1010;
            }


            //var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            //if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            //{
            //    throw new Exception("کاربر شناسایی نشد");
            //}

            var contributionEntity = _mapper.Map<ContributionBaseTbl>(dto);

            contributionEntity.UserID = userId;

            contributionEntity.CreatedAt = DateTime.Now;

            contributionEntity.UpdatedAt = DateTime.Now;

            contributionEntity.Status = dto.CashTypeId == PaymentCashTypeId? (byte)ContributionStatus.PendingPayment : (byte)ContributionStatus.Accept;

            var savedContribution = await _contributionBaseRepository.InsertContribution(contributionEntity);

            if (savedContribution == null)
            {
                throw new Exception("خطا در ثبت اطلاعات");
            }

            return savedContribution;


        }

        public async Task UpdateContribution(ContributionBaseTbl contribution)
        {
            await _contributionBaseRepository.UpdateContribution(contribution);
        }


        //تولید شماره رسید
        public async Task FinalizeReceiptContributionAsync(ContributionBaseTbl contribution)
        {
            if (!string.IsNullOrWhiteSpace(contribution.FinalReceiptNumber))
                return;

            contribution.Status = (byte)ContributionStatus.Accept;

            contribution.PaidAt = DateTime.Now;

            var nextNumber = await _contributionBaseRepository.GetNextReceiptSequence();

            var year = new System.Globalization.PersianCalendar().GetYear(DateTime.Now).ToString();

            contribution.FinalReceiptNumber = $"{year}/{nextNumber}";

            await _contributionBaseRepository.UpdateContribution(contribution);
        }
    }
}
