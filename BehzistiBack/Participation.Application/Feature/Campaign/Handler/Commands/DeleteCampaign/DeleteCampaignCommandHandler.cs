using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Request.Commands.DeleteCampaign;
//using Participation.Application.Feature.Campaign.Request.Commands.UpdateCampaign;
using Participation.Application.Feature.Campaign.Validator;
using Participation.Application.Responses;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Campaign.Handler.Commands.DeleteCampaign
{
    public class DeleteCampaignCommandHandler(ICampaignRepository _campaignRepository,IMapper _mapper,
        ILogger<DeleteCampaignCommandHandler> _logger) : IRequestHandler<DeleteCampaignCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(DeleteCampaignCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var campaign = await _campaignRepository.GetCampaignById(request.CampaignId);

            if (campaign is null)
            {
                _logger.LogError($"Campaign with id {request.CampaignId} does not exist");
                response.Id = request.CampaignId;
                response.Success = false;
                response.Message = "Delete Failed";
                return response;
               
            }
            else
            {
                await _campaignRepository.DeleteCampaign(campaign);
                response.Id = request.CampaignId;
                response.Success = true;
                response.Message = "Delete Successful";


                _logger.LogInformation($"Campaign with Id {request.CampaignId} Delete");
                return response;

            }
            
        }

    }
}

