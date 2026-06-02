using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Participation.Application.Contracts;
using Participation.Application.Feature.ContributionCancel.Request.Query;
using Participation.Domain.DbContext;
using Participation.Domain.Entity;
using Participation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ContributionCancel.Handler.Query
{
    public class GetPendingCancelRequestsQueryHandler(IContributionCancelRepository _cancelRepository, ParticipationDbContext _context,
        IMapper _mapper, IHttpContextAccessor _httpContextAccessor) : IRequestHandler<GetPendingCancelRequestsQuery, List<ContributionCancelRequestDto>>
    {
        public async Task<List<ContributionCancelRequestDto>> Handle(GetPendingCancelRequestsQuery request, CancellationToken cancellationToken)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return new List<ContributionCancelRequestDto>();
            }

            var currentUser = await _context.UserTbls.Include(x => x.UserRole)
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (currentUser == null)
            {
                return new List<ContributionCancelRequestDto>();
            }

            var requests = await _context
                .ContributionCancelRequestTbls
                .Include(x => x.ContributionBase)
                .Include(x => x.User)
                .Where(x =>  x.CurrentRoleID == currentUser.UserRoleId && x.Status == (byte)CancelRequestStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<ContributionCancelRequestDto>>(requests);
        }
    }
}