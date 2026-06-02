using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Application.Feature.CashCard.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.CashCard.Handler.Query
{
    public class GetAllCashCardQueryHandler : IRequestHandler<GetAllCashCardQuery, IEnumerable<CashCardDto>>
    {
        private readonly IMapper _mapper;
        private ICashCardRepository _cashcardrepository;


        public GetAllCashCardQueryHandler(ICashCardRepository cashcardrepository, IMapper mapper)
        {
            _mapper = mapper;
            _cashcardrepository = cashcardrepository;
        }
        public async Task<IEnumerable<CashCardDto>> Handle(GetAllCashCardQuery request, CancellationToken cancellationToken)
        {
            var cashcard = await _cashcardrepository.GetAllCards();
            return _mapper.Map<IEnumerable<CashCardDto>>(cashcard);
        }
    }
}
