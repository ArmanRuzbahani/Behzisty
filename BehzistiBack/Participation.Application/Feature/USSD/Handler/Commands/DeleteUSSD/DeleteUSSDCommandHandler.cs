using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Handler.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.USSD.Request.Commands.DeleteUSSD;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.USSD.Handler.Commands.DeleteUSSD
{
    public class DeleteUSSDCommandHandler(IUSSDRepository _ussdRepository, IMapper _mapper, IContributionBaseRepository _contributionRepository,
        ParticipationDbContext _context, ILogger<DeleteUSSDCommandHandler> _logger) : IRequestHandler<DeleteUSSDCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(DeleteUSSDCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var ussd = await _ussdRepository.GetUSSDById(request.UssdId);

                if (ussd is null)
                {
                    response.Id = request.UssdId;
                    response.Success = false;
                    response.Message = "Delete Failed";
                    return response;

                }

                var contributionId = ussd.ContributionBaseID;
                await _ussdRepository.DeleteUSSD(ussd);
                await _contributionRepository.DeleteContribution(contributionId);

                await transaction.CommitAsync();

                response.Success = true;
                response.Message = "Delete Successful";
                response.Id = request.UssdId;

                _logger.LogInformation($"USSD {request.UssdId} and Contribution {contributionId} deleted");

                return response;
            }

            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;

                _logger.LogError(ex, "DeleteUSSD failed");

                return response;
            }

        }

    }
}
