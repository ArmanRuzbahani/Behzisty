using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Handler.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.CashCard.Request.Commands.DeleteCashCard;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.CashCard.Handler.Commands.DeleteCash
{
    public class DeleteCashCardCommandHandler(ICashCardRepository _cashCardRepository, IMapper _mapper, IContributionBaseRepository _contributionRepository,
        ParticipationDbContext _context,ILogger<DeleteCashCardCommandHandler> _logger) : IRequestHandler<DeleteCashCardCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(DeleteCashCardCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var cashcard = await _cashCardRepository.GetCashCardById(request.CashCardId);

                if (cashcard is null)
                {
                    _logger.LogError($"CashCard with id {request.CashCardId} does not exist");
                    response.Id = request.CashCardId;
                    response.Success = false;
                    response.Message = "Delete Failed";
                    return response;

                }

                var contributionId = cashcard.ContributionBaseID;
                await _cashCardRepository.DeleteCashCard(cashcard);
                await _contributionRepository.DeleteContribution(contributionId);

                await transaction.CommitAsync();
                response.Id = request.CashCardId;
                response.Success = true;
                response.Message = "Delete Successful";

                _logger.LogInformation($"CashCard with Id {request.CashCardId} Delete");

                return response;

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;

                _logger.LogError(ex, "DeleteCashCard failed");

                return response;
            }

        }
    }
}
