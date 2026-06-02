using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Handler.Commands.DeleteCampaign;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Cash.Handler.Commands.DeleteCash
{
    public class DeleteCashCommandHandler(IChashRepository _cashRepository, IMapper _mapper, IContributionBaseRepository _contributionRepository,
        ParticipationDbContext _context,ILogger<DeleteCashCommandHandler> _logger) : IRequestHandler<DeleteCashCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(DeleteCashCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var cash = await _cashRepository.GetCashById(request.CashId);

                if (cash is null)
                {
                    response.Id = request.CashId;
                    response.Success = false;
                    response.Message = "Delete Failed";
                    return response;

                }

                var contributionId = cash.ContributionBaseID;
                await _cashRepository.DeleteCash(cash);
                await _contributionRepository.DeleteContribution(contributionId);

                await transaction.CommitAsync();

                response.Success = true;
                response.Message = "Delete Successful";
                response.Id = request.CashId;

                _logger.LogInformation($"Cash {request.CashId} and Contribution {contributionId} deleted");

                return response;
            }

            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Success = false;
                response.Message =ex.InnerException?.Message?? ex.Message;

                _logger.LogError(ex, "DeleteCash failed");

                return response;
            }

        }
           
    }
}
