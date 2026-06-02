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
    public class GetShoppingCardByIdQueryHandler : IRequestHandler<GetShoppingCardByIdQuery, ShoppingCardDto>
    {

        private readonly IMapper _mapper;
        private IShoppingCardRepository _shoppingCardrepository;

        public GetShoppingCardByIdQueryHandler(IMapper mapper, IShoppingCardRepository shoppingCardrepository)
        {
            _mapper = mapper;
            _shoppingCardrepository = shoppingCardrepository;
        }
        public async Task<ShoppingCardDto> Handle(GetShoppingCardByIdQuery request, CancellationToken cancellationToken)
        {
            var shopping = await _shoppingCardrepository.GetShoppingCardById(request.ShoppingCradId);
            return _mapper.Map<ShoppingCardDto>(shopping);
        }
    }
}
