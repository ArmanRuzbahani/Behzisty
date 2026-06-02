using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Handler.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Validator;
using Participation.Application.Feature.Check.Request.Command.CreateCheck;
using Participation.Application.Feature.Check.Validator;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using Participation.Domain.Entity;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Check.Handler.Command.CreateCheck
{
    public class CreateCheckCommandHandler(ICheckeRepository _checkeRepository, IContributionService _contributionService, ParticipationDbContext _context,
                                      IMapper _mapper, ILogger<CreateCheckCommandHandler> _logger) : IRequestHandler<CreateCheckCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(CreateCheckCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var validator = new CreateCheckCommandValidator();
            var validationResult = await validator.ValidateAsync(request);

            if (validationResult.IsValid == false)
            {
                response.Success = false;
                response.Message = "Creation Failed";
                response.Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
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
            
                var entity = _mapper.Map<ReceivedCheckTbl>(request);
                entity.CreatedAt = DateTime.Now;
                entity.UpdatedAt = DateTime.Now;
                entity.ContributionBaseID = contribution.ContributionBaseID;
                var result = await _checkeRepository.InsertCheck(entity);
                await _contributionService.FinalizeReceiptContributionAsync(contribution);//شماره رسید
                await transaction.CommitAsync();
                response.Id = result.ReceivedCheckID;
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
