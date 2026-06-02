using MediatR;
using Participation.Application.Responses;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Campaign.Request.Query
{
    public sealed record GetCampaignByIdQuery(int CampaignId) : IRequest<CampaignDto>;

}
