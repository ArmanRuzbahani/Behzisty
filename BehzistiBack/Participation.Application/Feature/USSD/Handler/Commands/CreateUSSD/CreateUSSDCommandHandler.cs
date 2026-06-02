using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Handler.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Validator;
using Participation.Application.Feature.USSD.Request.Commands.CreateUSSD;
using Participation.Application.Feature.USSD.Validator;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using Participation.Domain.Entity;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.USSD.Handler.Commands.CreateUSSD
{
    public class CreateUSSDCommandHandler(IUSSDRepository _ussdrepository, IContributionService _contributionService, ParticipationDbContext _context,
                                      IMapper _mapper, ILogger<CreateUSSDCommandHandler> _logger) : IRequestHandler<CreateUSSDCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(CreateUSSDCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var validator = new CreateUSSDCommandValidator();
            var validationResult = await validator.ValidateAsync(request);

            if (validationResult.IsValid == false)
            {
                response.Success = false;
                response.Message = "Creation Failed";
                response.Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return response;
            }
            using var transaction = await _context.Database.BeginTransactionAsync();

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
                            ProvinceID = request.ProvinceID,
                            CityID = request.CityID,
                            CenterID = request.CenterID
                        }, cancellationToken);

                // create USSD
                var entity = _mapper.Map<USSDTbl>(request);
                entity.CreatedAt = DateTime.Now;
                entity.UpdatedAt = DateTime.Now;
                entity.ContributionBaseID = contribution.ContributionBaseID;
                var result = await _ussdrepository.InsertUSSD(entity);
                await _contributionService.FinalizeReceiptContributionAsync(contribution);//شماره رسید

                // روش پرداخت
                if (request.Ussds != null && request.Ussds.Any())
                {
                    var ussds = _mapper.Map<List<USSDPaymentTbl>>(request.Ussds);

                    foreach (var ussd in ussds)
                    {
                        ussd.UssdID = result.UssdID;
                        ussd.CreatedAt = DateTime.Now;
                        ussd.UpdatedAt = DateTime.Now;
                    }

                    await _ussdrepository.InsertUSSDPaymentss(ussds);
                }

                await transaction.CommitAsync();


                response.Id = result.UssdID;
                response.Success = true;
                response.Message = "Creation Successful";

                return response;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Success = false;

                response.Message = ex.Message;

                return response;
            }
        }
    }
}
