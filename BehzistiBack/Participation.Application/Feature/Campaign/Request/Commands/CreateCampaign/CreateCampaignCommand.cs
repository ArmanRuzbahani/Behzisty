using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Participation.Application.Responses;
using Participation.Domain.Entity;
using Participation.Domain.Enums;

namespace Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign
{
    public sealed record CreateCampaignCommand(
    string Title,
    CampaignScope Scope,
    int ProvinceId,
    List<int> ParticipationProvinceOptionId,
    int MeasurementId,
    DateTime StartAt,
    DateTime? EndAt,
    string? Description,
    List<CreateCampaignGoalDto> Goals
    ) : IRequest<BaseCommandResponse>;

}

