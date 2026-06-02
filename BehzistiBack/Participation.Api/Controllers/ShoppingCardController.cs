using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Application.Feature.ShoppingCard.Handler.Query;
using Participation.Application.Feature.ShoppingCard.Request.Commands.CreateShoppingCard;
using Participation.Application.Feature.ShoppingCard.Request.Commands.DeleteShoppingCard;
using Participation.Application.Feature.ShoppingCard.Request.Query;
using Participation.Domain.Entity;
using Participation.Domain.Models;

namespace Participation.Api.Controllers
{

    [ApiController]
    [Route("api/ShoppingCard")]
    public class ShoppingCardController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ILogger<ShoppingCardController> _logger;
        private readonly IShoppingCardRepository _shoppingCardRepository;

        public ShoppingCardController(IMediator mediator, IMapper mapper, ILogger<ShoppingCardController> logger, IShoppingCardRepository shoppingCardRepository)
        {
            _mediator = mediator;
            _mapper = mapper;
            _logger = logger;
            _shoppingCardRepository = shoppingCardRepository;
        }

        [HttpGet]
        public async Task<ActionResult<ShoppingCardDto>> GetAllShoppingCard()
        {
            var result = await _mediator.Send(new GetAllShoppingCardQuery());
            return Ok(result);
        }

        [HttpGet("{ShoppingCardId}")]
        public async Task<ActionResult<ShoppingCardDto>> GetSgoppingCardById(int ShoppingCardId)
        {
            var result = await _mediator.Send(new GetShoppingCardByIdQuery(ShoppingCardId));
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateShoppingCard")]
        public async Task<ActionResult<int>> InsertShoppingCard([FromBody] CreateShoppingCardCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        //[HttpPut]
        //[Route("UpdateCash")]
        //public async Task<ActionResult<int>> UpdateCash([FromBody] UpdateCashCommand command)
        //{
        //    var result = await _mediator.Send(command);
        //    return Ok(result);
        //}

        [HttpDelete]
        [Route("DeleteShoppingCard")]
        public async Task<ActionResult> DeleteShoppingCard([FromBody] DeleteShoppingCardCommand delete)
        {
            var result = await _mediator.Send(delete);
            return Ok(result);
        }

        [HttpGet("Shopping")]
        public async Task<ActionResult<IReadOnlyList<ShoppingTbl>>> GetShopping()
        {
            var result = await _shoppingCardRepository.GetShopping();
            var dtos = _mapper.Map<IReadOnlyList<ShoppingDto>>(result);
            return Ok(dtos);

        }
    }
}

    