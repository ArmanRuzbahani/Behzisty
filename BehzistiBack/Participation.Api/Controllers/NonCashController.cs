using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Application.Feature.NonCash.Request.Command.CreateNonCash;
using Participation.Application.Feature.NonCash.Request.Command.DeleteNonCash;
using Participation.Application.Feature.NonCash.Request.Query;
using Participation.Domain.Entity;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/NonCash")]
    public class NonCashController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<NonCashController> _logger;
        public NonCashController(IMediator mediator, ILogger<NonCashController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<NonCashDto>> GetAllNonCash()
        {
            var result = await _mediator.Send(new GetAllNonCashQuery());
            return Ok(result);
        }

        [HttpGet("{NonCashId}")]
        public async Task<ActionResult<NonCashDto>> GetNonCashById(int NonCashId)
        {
            var result = await _mediator.Send(new GetNonCashByIdQuery(NonCashId));
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateNonCash")]
        public async Task<ActionResult<int>> InsertNonCash([FromBody] CreateNonCashCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete]
        [Route("DeleteNonCash")]
        public async Task<ActionResult> DeleteNonCash([FromBody] DeleteNonCashCommand delete)
        {
            var result = await _mediator.Send(delete);
            return Ok(result);
        }
    }
}

