using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Application.Feature.USSD.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.USSD.Handler.Query
{
    public class GetAllUSSDQueryHandler : IRequestHandler<GetAllUSSDQuery, IEnumerable<USSDDto>>
    {

        private readonly IMapper _mapper;
        private IUSSDRepository _ussdrepository;


        public GetAllUSSDQueryHandler(IUSSDRepository ussdrepository, IMapper mapper)
        {
            _mapper = mapper;
            _ussdrepository = ussdrepository;
        }

        public async Task<IEnumerable<USSDDto>> Handle(GetAllUSSDQuery request, CancellationToken cancellationToken)
        {
            var ussd = await _ussdrepository.GetAllUSSSDs();
            return _mapper.Map<IEnumerable<USSDDto>>(ussd);
        }
        
    }
}