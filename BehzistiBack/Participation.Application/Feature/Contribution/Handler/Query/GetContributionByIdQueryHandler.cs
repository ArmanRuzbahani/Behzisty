using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Request.Query;
using Participation.Application.Feature.Contribution.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Contribution.Handler.Query
{
    public class GetContributionByIdQueryHandler : IRequestHandler<GetContributionByIdQuery, ContributionBaseDto>
    {
        private readonly IMapper _mapper;
        private readonly IContributionBaseRepository _contributionBaseRepository;

        public GetContributionByIdQueryHandler(IMapper mapper, IContributionBaseRepository contributionBaseRepository)
        {
            _mapper = mapper;
            _contributionBaseRepository = contributionBaseRepository;

        }

        public async Task<ContributionBaseDto> Handle(GetContributionByIdQuery request, CancellationToken cancellationToken)
        {
            var contribution = await _contributionBaseRepository.GetContributionById(request.ContributionId);
            return _mapper.Map<ContributionBaseDto>(contribution);
        }
    }
}
