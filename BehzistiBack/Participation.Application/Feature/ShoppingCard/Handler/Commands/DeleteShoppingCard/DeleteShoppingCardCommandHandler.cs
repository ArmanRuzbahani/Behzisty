using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Handler.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.ShoppingCard.Request.Commands.DeleteShoppingCard;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ShoppingCard.Handler.Commands.DeleteShoppingCard
{
    public class DeleteShoppingCardCommandHandler(IShoppingCardRepository _shoppingCardRepository, IMapper _mapper, IContributionBaseRepository _contributionRepository,
        ParticipationDbContext _context, ILogger<DeleteShoppingCardCommandHandler> _logger) : IRequestHandler<DeleteShoppingCardCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(DeleteShoppingCardCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var shopping = await _shoppingCardRepository.GetShoppingCardById(request.ShoppingCardId);

                if (shopping is null)
                {
                    response.Id = request.ShoppingCardId;
                    response.Success = false;
                    response.Message = "Delete Failed";
                    return response;

                }

                var contributionId = shopping.ContributionBaseID;
                await _shoppingCardRepository.DeleteShoppingCard(shopping);
                await _contributionRepository.DeleteContribution(contributionId);

                await transaction.CommitAsync();

                response.Success = true;
                response.Message = "Delete Successful";
                response.Id = request.ShoppingCardId;

                _logger.LogInformation($"Cash {request.ShoppingCardId} and Contribution {contributionId} deleted");

                return response;
            }

            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;

                _logger.LogError(ex, "DeleteCash failed");

                return response;
            }

        }

    }
}
