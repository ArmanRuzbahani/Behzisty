using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Application.Feature.ShoppingCard.Request.Query;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ShoppingCard.Handler.Query
{
    public class GetAllShoppingCardQueryHandler : IRequestHandler<GetAllShoppingCardQuery, IEnumerable<ShoppingCardDto>>
    {


        private readonly IMapper _mapper;
        private IShoppingCardRepository _shoppingCardrepository;

        public GetAllShoppingCardQueryHandler(IShoppingCardRepository shoppingCardrepository, IMapper mapper)
        {
            _mapper = mapper;
            _shoppingCardrepository = shoppingCardrepository;
        }

        public async Task<IEnumerable<ShoppingCardDto>> Handle(GetAllShoppingCardQuery request, CancellationToken cancellationToken)
        {
            var shopping= await _shoppingCardrepository.GetAllShoppingCard();
            return _mapper.Map<IEnumerable<ShoppingCardDto>>(shopping);
        }
    }
}
