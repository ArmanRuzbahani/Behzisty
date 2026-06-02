using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Participation.Application.Feature.ContributionCancel.Request.Query;
using Participation.Domain.DbContext;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ContributionCancel.Handler.Query
{
    public class GetCancelRequestDetailQueryHandler(ParticipationDbContext _context, IMapper _mapper
    ) : IRequestHandler<GetCancelRequestDetailQuery, ContributionCancelRequestDto>
    {
        public async Task<ContributionCancelRequestDto> Handle(GetCancelRequestDetailQuery request, CancellationToken cancellationToken)
        {
            var entity = await _context.ContributionCancelRequestTbls
                .Include(x => x.ContributionBase)
                .Include(x => x.User)
                .Include(x => x.CurrentRole)
                .Include(x => x.CancelReason)
                .Include(x => x.FileTbls)
                .Include(x => x.ContributionCancelHistoryTbls).ThenInclude(x => x.User)
                .FirstOrDefaultAsync(x => x.CancelRequestID == request.CancelRequestID,cancellationToken);

            if (entity == null)
            {
                throw new Exception("درخواست لغو یافت نشد.");
            }

            return _mapper.Map<ContributionCancelRequestDto>(entity);
        }
    }
}