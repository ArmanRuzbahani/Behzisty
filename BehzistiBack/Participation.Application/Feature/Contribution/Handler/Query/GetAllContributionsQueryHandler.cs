using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Request.Query;
using Participation.Application.Feature.Contribution.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Contribution.Handler.Query
{
    public class GetAllContributionsQueryHandler : IRequestHandler<GetAllContributionsQuery, IEnumerable<ContributionBaseDto>>
    {
        private readonly IMapper _mapper;
        private IContributionBaseRepository _contributionBaseRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public GetAllContributionsQueryHandler(IMapper mapper, IContributionBaseRepository contributionBaseRepository, IHttpContextAccessor httpContextAccessor)
        {
            _mapper = mapper;
            _contributionBaseRepository = contributionBaseRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IEnumerable<ContributionBaseDto>> Handle(GetAllContributionsQuery request, CancellationToken cancellationToken)
        {
            //var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            //if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            //{
            //    return Enumerable.Empty<ContributionBaseDto>();
            //}
            var contributions = await _contributionBaseRepository.GetAllContributions();
            return _mapper.Map<IEnumerable<ContributionBaseDto>>(contributions);
        }
    }
}
