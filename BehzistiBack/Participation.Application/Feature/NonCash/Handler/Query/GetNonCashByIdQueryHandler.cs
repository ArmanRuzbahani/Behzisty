using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Application.Feature.NonCash.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.NonCash.Handler.Query
{
    public class GetNonCashByIdQueryHandler : IRequestHandler<GetNonCashByIdQuery, NonCashDto>
    {
        private readonly IMapper _mapper;
        private INonCashRepository _nonCashrepository;

        public GetNonCashByIdQueryHandler(IMapper mapper, INonCashRepository noncashrepository)
        {
            _mapper = mapper;
            _nonCashrepository = noncashrepository;
        }

        public async Task<NonCashDto> Handle(GetNonCashByIdQuery request, CancellationToken cancellationToken)
        {
            var nonCash = await _nonCashrepository.GetNonCashById(request.NonCashId);
            return _mapper.Map<NonCashDto>(nonCash);
        }
    }
}
