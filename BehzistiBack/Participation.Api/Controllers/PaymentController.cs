using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Feature.Payment.Request.Command.CreatePayment;
using Participation.Application.Feature.Payment.Request.Command.VerifyPayment;
using Participation.Application.Responses;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/Payment")]
    public class PaymentController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(IMediator mediator, ILogger<PaymentController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("CreatePayment")]
        public async Task<ActionResult<BaseCommandResponse>> CreatePayment([FromBody] CreatePaymentCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("VerifyPayment")]
        public async Task<ActionResult<BaseCommandResponse>> VerifyPayment([FromBody] VerifyPaymentCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback([FromQuery] string authority)
        {
            var result =await _mediator.Send(new VerifyPaymentCommand(authority));
            return Ok(result);
        }
    }
}
