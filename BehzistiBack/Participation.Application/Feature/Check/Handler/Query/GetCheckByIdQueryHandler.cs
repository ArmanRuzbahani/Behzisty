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
    public class GetCheckByIdQueryHandler : IRequestHandler<GetCheckByIdQuery, CheckDto>
    {

        private readonly IMapper _mapper;
        private ICheckeRepository _checkeRepository;

        public GetCheckByIdQueryHandler(ICheckeRepository checkeRepository, IMapper mapper)
        {
            _mapper = mapper;
            _checkeRepository = checkeRepository;
        }

        public async Task<CheckDto> Handle(GetCheckByIdQuery request, CancellationToken cancellationToken)
        {
            var check = await _checkeRepository.GetCheckById(request.CheckId);
            return _mapper.Map<CheckDto>(check);
        }
        


    }
}
