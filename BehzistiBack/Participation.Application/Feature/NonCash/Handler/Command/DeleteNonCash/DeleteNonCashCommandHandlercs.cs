using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Handler.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.NonCash.Request.Command.DeleteNonCash;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.NonCash.Handler.Command.DeleteNonCash
{
    public class DeleteNonCashCommandHandlercs(INonCashRepository _nonCashRepository, IMapper _mapper, IContributionBaseRepository _contributionRepository,
        ParticipationDbContext _context, ILogger<DeleteNonCashCommandHandlercs> _logger) : IRequestHandler<DeleteNonCashCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(DeleteNonCashCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var nonCash = await _nonCashRepository.GetNonCashById(request.nonCashId);

                if (nonCash is null)
                {
                    response.Id = request.nonCashId;
                    response.Success = false;
                    response.Message = "Delete Failed";
                    return response;

                }

                var contributionId = nonCash.ContributionBaseID;
                await _nonCashRepository.DeleteNonCash(nonCash);
                await _contributionRepository.DeleteContribution(contributionId);

                await transaction.CommitAsync();

                response.Success = true;
                response.Message = "Delete Successful";
                response.Id = request.nonCashId;

                _logger.LogInformation($"NonCash {request.nonCashId} and Contribution {contributionId} deleted");

                return response;
            }

            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;

                _logger.LogError(ex, "DeleteNonCash failed");

                return response;
            }

        }

    }
}

