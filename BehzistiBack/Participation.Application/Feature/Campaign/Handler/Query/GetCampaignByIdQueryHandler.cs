using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Request.Query;
using Participation.Application.Responses;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Campaign.Handler.Query
{
    public class GetCampaignByIdQueryHandler : IRequestHandler<GetCampaignByIdQuery, CampaignDto>
    {
        private readonly IMapper _mapper;
        private readonly ICampaignRepository _campaignrepository;

        public GetCampaignByIdQueryHandler(IMapper mapper, ICampaignRepository campaignrepository)
        {
            _mapper = mapper;
            _campaignrepository = campaignrepository;

        }
        public async Task<CampaignDto> Handle(GetCampaignByIdQuery request, CancellationToken cancellationToken)
        {

             var campaign = await _campaignrepository.GetCampaignById(request.CampaignId);
             return _mapper.Map<CampaignDto>(campaign);


        }
    }
}
