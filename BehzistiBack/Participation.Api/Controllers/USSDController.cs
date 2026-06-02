using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Contracts;
using Participation.Application.Feature.CashCard.Request.Commands.CreateCashCard;
using Participation.Application.Feature.CashCard.Request.Commands.DeleteCashCard;
using Participation.Application.Feature.CashCard.Request.Query;
using Participation.Application.Feature.USSD.Request.Commands.CreateUSSD;
using Participation.Application.Feature.USSD.Request.Commands.DeleteUSSD;
using Participation.Application.Feature.USSD.Request.Query;
using Participation.Domain.Entity;
using Participation.Domain.Models;
using Participation.Infrastructure.Repository;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/USSD")]
    public class USSDController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<USSDController> _logger;
        private readonly IMapper _mapper;
        private readonly IUSSDRepository _ussdRepository;


        public USSDController(IMediator mediator, ILogger<USSDController> logger, IMapper mapper, IUSSDRepository ussdRepository)
        {
            _mediator = mediator;
            _logger = logger;
            _mapper = mapper;
            _ussdRepository = ussdRepository;
        }

        [HttpGet]
        public async Task<ActionResult<USSDDto>> GetAllUSSD()
        {
            var result = await _mediator.Send(new GetAllUSSDQuery());
            return Ok(result);
        }

        [HttpGet("{USSDId}")]
        public async Task<ActionResult<USSDDto>> GetUSSDById(int USSDId)
        {
            var result = await _mediator.Send(new GetUSSDByIdQuery(USSDId));
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateUSSD")]
        public async Task<ActionResult<int>> InsertUSSD([FromBody] CreateUSSDCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete]
        [Route("DeleteUSSD")]
        public async Task<ActionResult> DeleteUSSD([FromBody] DeleteUSSDCommand delete)
        {
            var result = await _mediator.Send(delete);
            return Ok(result);
        }


        [HttpGet("USSDPaymentMethod")]
        public async Task<ActionResult<IReadOnlyList<USSDPaymentMethodTbl>>> GetAllUSSDPaymentMethod()
        {
            var result = await _ussdRepository.GetAllUSSDPaymentMethod();
            var dtos = _mapper.Map<IReadOnlyList<USSDPaymentMethodDto>>(result);
            return Ok(dtos);

        }

    }
}