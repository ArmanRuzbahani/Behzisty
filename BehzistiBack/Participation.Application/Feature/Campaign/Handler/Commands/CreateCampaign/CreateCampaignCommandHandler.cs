using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign;
using Participation.Application.Feature.Campaign.Validator;
using Participation.Application.Responses;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Campaign.Handler.Commands.CreateCampaign
{
    public class CreateCampaignCommandHandler(ICampaignRepository _campaignrepository,
                                  IMapper _mapper, ILogger<CreateCampaignCommandHandler> _logger) : IRequestHandler<CreateCampaignCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var validator = new CreateCampaignCommandValidator();
            var validationResult = await validator.ValidateAsync(request);

            if (validationResult.IsValid == false)
            {
                response.Success = false;
                response.Message = "Creation Failed";
                response.Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return response;

            }

            var campaign = _mapper.Map<CampaignTbl>(request);

            //نوع پویش ملی و استانی
            if (request.Scope == CampaignScope.Provincial)
            {
                campaign.ProvinceID = request.ProvinceId;
            }

            else if (request.Scope == CampaignScope.National)
            {
                campaign.ProvinceID = null;
            }

            var result = await _campaignrepository.InsertCampaign(campaign);

            if (result == null || result.CampaignID == 0)
            {
                response.Success = false;
                response.Message = "Failed to create campaign";
                return response;
            }

            if (request.Scope == CampaignScope.National && request.ParticipationProvinceOptionId != null && request.ParticipationProvinceOptionId.Any())
            {
                foreach (var provinceId in request.ParticipationProvinceOptionId)
                {
                    var campaignProvince = new CampaignProvinceTbl
                    {
                        CampaignID = result.CampaignID,
                        ParticipationProvinceOptionID = provinceId,
                    };
                    await _campaignrepository.AddCampaignProvince(campaignProvince);
                }
                _logger.LogInformation($"Added {request.ParticipationProvinceOptionId.Count} provinces for national campaign {result.CampaignID}");
            }


            // ذخیره Goals
            _logger.LogInformation($"Goals count in request: {request.Goals?.Count ?? 0}");

            if (request.Goals != null && request.Goals.Any())
            {
                _logger.LogInformation($"Request Goals count: {request.Goals.Count}");

                var goals = _mapper.Map<List<CampaignGoalTbl>>(request.Goals);
                _logger.LogInformation($"Mapped Goals count: {goals?.Count ?? 0}");

                foreach (var goal in goals)
                {
                    goal.CampaignId = result.CampaignID;
                    goal.CreatedAt = DateTime.Now;
                    goal.UpdatedAt = DateTime.Now;
                    _logger.LogInformation($"Goal: TypeId={goal.CampaignGoalTypeId}, Title={goal.Title}");

                }
                //await _campaignrepository.InsertCampaignGoals(goals);
                try
                {
                    await _campaignrepository.InsertCampaignGoals(goals);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to insert goals for campaign {CampaignId}", result.CampaignID);
                    response.Success = false;
                    response.Message = "Failed to save goals";
                    return response;
                }
            }
          

            response.Success = true;
            response.Id = result.CampaignID;
            response.Message = "Creation Successful";

            _logger.LogInformation($"Campaign with Id {result.CampaignID} created");

            return response;  
        }
    }
}








