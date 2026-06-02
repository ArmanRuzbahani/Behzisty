using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Handler.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.Check.Request.Command.DeleteCheck;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Check.Handler.Command.DeleteCheck
{
    public class DeleteCheckCommandHandler(ICheckeRepository _checkeRepository, IMapper _mapper, IContributionBaseRepository _contributionRepository,
        ParticipationDbContext _context,ILogger<DeleteCheckCommandHandler> _logger) : IRequestHandler<DeleteCheckCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(DeleteCheckCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var check = await _checkeRepository.GetCheckById(request.CheckId);

                if (check is null)
                {
                    response.Id = request.CheckId;
                    response.Success = false;
                    response.Message = "Delete Failed";
                    return response;

                }

                var contributionId = check.ContributionBaseID;
                var files = await _context.FileTbls.Where(x => x.ReceivedCheckID == request.CheckId).ToListAsync();
                _context.FileTbls.RemoveRange(files);
                await _context.SaveChangesAsync();
                await _checkeRepository.DeleteCheck(check);
                await _contributionRepository.DeleteContribution(contributionId);

                await transaction.CommitAsync();

                response.Id = request.CheckId;
                response.Success = true;
                response.Message = "Delete Successful";

                _logger.LogInformation($"Check with Id {request.CheckId} Delete");

                return response;

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;

                _logger.LogError(ex, "DeleteCheck failed");

                return response;
            }
        }
    }
}
