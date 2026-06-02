using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Application.Feature.Check.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Check.Handler.Query
{
    public class GetAllCheckQueryHandler : IRequestHandler<GetAllCheckQuery, IEnumerable<CheckDto>>
    {

        private readonly IMapper _mapper;
        private ICheckeRepository _checkeRepository;

        public GetAllCheckQueryHandler(ICheckeRepository checkeRepository, IMapper mapper)
        {
            _mapper = mapper;
            _checkeRepository = checkeRepository;
        }

        public async Task<IEnumerable<CheckDto>> Handle(GetAllCheckQuery request, CancellationToken cancellationToken)
        {
            var check = await _checkeRepository.GetAllCheck();
            return _mapper.Map<IEnumerable<CheckDto>>(check);
        }
    }
}
