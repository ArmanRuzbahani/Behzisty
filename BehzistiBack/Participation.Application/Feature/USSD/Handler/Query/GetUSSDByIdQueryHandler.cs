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
    internal class GetUSSDByIdQueryHandler : IRequestHandler<GetUSSDByIdQuery, USSDDto>
    {
        private readonly IMapper _mapper;
        private IUSSDRepository _ussdrepository;

        public GetUSSDByIdQueryHandler(IMapper mapper, IUSSDRepository ussdrepository)
        {
            _mapper = mapper;
            _ussdrepository = ussdrepository;
        }

        public async Task<USSDDto> Handle(GetUSSDByIdQuery request, CancellationToken cancellationToken)
        {
            var ussd = await _ussdrepository.GetUSSDById(request.UssdId);
            return _mapper.Map<USSDDto>(ussd);
        }

        
    }
}
