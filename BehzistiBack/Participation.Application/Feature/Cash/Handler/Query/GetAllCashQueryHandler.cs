using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Cash.Handler.Query
{
    public class GetAllCashsQueryHandler : IRequestHandler<GetAllCashQuery, IEnumerable<CashDto>>
    {

        private readonly IMapper _mapper;
        private IChashRepository _cashrepository;


        public GetAllCashsQueryHandler(IChashRepository cashrepository, IMapper mapper)
        {
            _mapper = mapper;
            _cashrepository = cashrepository;
        }

        public async Task<IEnumerable<CashDto>> Handle(GetAllCashQuery request, CancellationToken cancellationToken)
        {
            var cash = await _cashrepository.GetAllCashs();
            return _mapper.Map<IEnumerable<CashDto>>(cash);
        }
    }
}
