using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign;
using Participation.Application.Feature.Campaign.Request.Commands.DeleteCampaign;
//using Participation.Application.Feature.Campaign.Request.Commands.UpdateCampaign;
using Participation.Application.Feature.Campaign.Request.Query;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Domain.Entity;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/Cash")]
    public class CashController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CashController> _logger;

        public CashController(IMediator mediator, ILogger<CashController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<CashDto>> GetAllCash()
        {
            var result = await _mediator.Send(new GetAllCashQuery());
            return Ok(result);
        }

        [HttpGet("{CashId}")]
        public async Task<ActionResult<CashDto>> GetcashById(int CashId)
        {
            var result = await _mediator.Send(new GetCashByIdQuery(CashId));
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateCash")]
        public async Task<ActionResult<int>> InsertCash([FromBody] CreateCashCommand command)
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
        [Route("DeleteCash")]
        public async Task<ActionResult> DeleteCash([FromBody] DeleteCashCommand delete)
        {
            var result = await _mediator.Send(delete);
            return Ok(result);
        }
    }
}
