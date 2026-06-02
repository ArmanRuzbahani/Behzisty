using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Handler.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Validator;
using Participation.Application.Feature.CashCard.Request.Commands.CreateCashCard;
using Participation.Application.Feature.CashCard.Validator;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using Participation.Domain.Entity;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.CashCard.Handler.Commands.CreateCash
{
    public class CreateCashCardCommandHandler(ICashCardRepository _cashcardrepository, IContributionService _contributionService, ParticipationDbContext _context,
                                      IMapper _mapper, ILogger<CreateCashCardCommandHandler> _logger) : IRequestHandler<CreateCashCardCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(CreateCashCardCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var validator = new CreateCashCardCommandValidator();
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
                            CashTypeId = request.CashTypeId,
                            Amount = request.Amount,
                            ReciveDate = request.ReciveDate,
                            ContributionPurposeId = request.ContributionPurposeId,
                            CreditedDate = request.CreditedDate,
                            ReceiptNumber = request.ReceiptNumber,
                            ProvinceID = request.ProvinceID,
                            CityID = request.CityID,
                            CenterID = request.CenterID
                        }, cancellationToken);

                // create cash card
                var entity = _mapper.Map<CashCardTbl>(request);
                entity.CreatedAt = DateTime.Now;
                entity.UpdatedAt = DateTime.Now;
                entity.ContributionBaseID = contribution.ContributionBaseID;
                var result = await _cashcardrepository.InsertCashCard(entity);
                await _contributionService.FinalizeReceiptContributionAsync(contribution);//شماره رسید
                await transaction.CommitAsync();
                response.Id = result.CashCardID;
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
