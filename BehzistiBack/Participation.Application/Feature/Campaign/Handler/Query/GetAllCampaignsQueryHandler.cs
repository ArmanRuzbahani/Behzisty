using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Campaign.Handler.Query
{
    public class GetAllCampaignsQueryHandler : IRequestHandler<GetAllCampaignsQuery, IEnumerable<CampaignDto>>
    {
        private readonly IMapper _mapper;
        private ICampaignRepository _campaignrepository;

        public GetAllCampaignsQueryHandler(IMapper mapper, ICampaignRepository campaignrepository)
        {
            _mapper = mapper;
            _campaignrepository = campaignrepository;
        }

        public async Task<IEnumerable<CampaignDto>> Handle(GetAllCampaignsQuery request, CancellationToken cancellationToken)
        {
            var campaigns = await _campaignrepository.GetAllCampaigns();
            return _mapper.Map<IEnumerable<CampaignDto>>(campaigns);
        }
    }
}
