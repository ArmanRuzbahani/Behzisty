using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Application.Feature.CashCard.Request.Commands.CreateCashCard;
using Participation.Application.Feature.CashCard.Request.Commands.DeleteCashCard;
using Participation.Application.Feature.CashCard.Request.Query;
using Participation.Domain.Entity;
using Participation.Domain.Models;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/CashCard")]
    public class CashCardController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CashCardController> _logger;
        private readonly IMapper _mapper;
        private readonly ICashCardRepository _cashcardRepository;


        public CashCardController(IMediator mediator, ILogger<CashCardController> logger, IMapper mapper, ICashCardRepository cashcardRepository)
        {
            _mediator = mediator;
            _logger = logger;
            _mapper = mapper;
            _cashcardRepository = cashcardRepository;
        }

        [HttpGet]
        public async Task<ActionResult<CashCardDto>> GetAllCashCard()
        {
            var result = await _mediator.Send(new GetAllCashCardQuery());
            return Ok(result);
        }

        [HttpGet("{CashCardId}")]
        public async Task<ActionResult<CashCardDto>> GetCashCardById(int CashCardId)
        {
            var result = await _mediator.Send(new GetCashCardByIdQuery(CashCardId));
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateCashCard")]
        public async Task<ActionResult<int>> InsertCashCard([FromBody] CreateCashCardCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete]
        [Route("DeleteCashCrad")]
        public async Task<ActionResult> DeleteCash([FromBody] DeleteCashCardCommand delete)
        {
            var result = await _mediator.Send(delete);
            return Ok(result);
        }


        [HttpGet("Bank")]
        public async Task<ActionResult<IReadOnlyList<BankTbl>>> GetBank()
        {
            var result = await _cashcardRepository.GetBank();
            var dtos = _mapper.Map<IReadOnlyList<BankDto>>(result);
            return Ok(dtos);
        }
    }
}