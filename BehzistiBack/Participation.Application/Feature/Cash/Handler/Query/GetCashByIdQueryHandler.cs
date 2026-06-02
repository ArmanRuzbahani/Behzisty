using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Request.Query;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Cash.Handler.Query
{
    public class GetCashByIdQueryHandler : IRequestHandler<GetCashByIdQuery, CashDto>
    {
        private readonly IMapper _mapper;
        private IChashRepository _cashrepository;

        public GetCashByIdQueryHandler(IMapper mapper, IChashRepository cashrepository)
        {
            _mapper = mapper;
            _cashrepository = cashrepository;
        }
        public async Task<CashDto> Handle(GetCashByIdQuery request, CancellationToken cancellationToken)
        {
            var cash = await _cashrepository.GetCashById(request.CashId);
            return _mapper.Map<CashDto>(cash);
        }
    }
}
