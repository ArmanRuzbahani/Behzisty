using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Campaign.Request.Commands.DeleteCampaign
{
    public sealed record DeleteCampaignCommand(int CampaignId) : IRequest<BaseCommandResponse>;

}
