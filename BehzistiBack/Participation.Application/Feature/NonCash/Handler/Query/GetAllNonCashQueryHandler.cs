using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.NonCash.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.NonCash.Handler.Query
{
    public class GetAllNonCashQueryHandler : IRequestHandler<GetAllNonCashQuery, IEnumerable<NonCashDto>>
    {

        private readonly IMapper _mapper;
        private INonCashRepository _nonCashrepository;


        public GetAllNonCashQueryHandler(INonCashRepository nonCashrepository, IMapper mapper)
        {
            _mapper = mapper;
            _nonCashrepository = nonCashrepository;
        }
        public async Task<IEnumerable<NonCashDto>> Handle(GetAllNonCashQuery request, CancellationToken cancellationToken)
        {
            var cash = await _nonCashrepository.GetAllNonCashs();
            return _mapper.Map<IEnumerable<NonCashDto>>(cash);
        }
    }

}
