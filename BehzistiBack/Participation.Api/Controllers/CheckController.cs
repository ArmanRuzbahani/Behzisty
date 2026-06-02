using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Request.Commands.UploadCampaignMedia;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.Cash.Request.Query;
using Participation.Application.Feature.Check.Request.Command.CreateCheck;
using Participation.Application.Feature.Check.Request.Command.DeleteCheck;
using Participation.Application.Feature.Check.Request.Query;
using Participation.Application.Feature.Check.Request.UploadCheckMedia;
using Participation.Domain.Entity;
using Participation.Domain.Models;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/Check")]
    public class CheckController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CheckController> _logger;
        private readonly IMapper _mapper;
        private readonly ICheckeRepository _checkRepository;
        public CheckController(IMediator mediator, ILogger<CheckController> logger, ICheckeRepository checkRepository, IMapper mapper)
        {
            _mediator = mediator;
            _logger = logger;
            _checkRepository = checkRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<CheckDto>> GetAllCheck()
        {
            var result = await _mediator.Send(new GetAllCheckQuery());
            return Ok(result);
        }

        [HttpGet("{CheckId}")]
        public async Task<ActionResult<CashDto>> GetCheckById(int CheckId)
        {
            var result = await _mediator.Send(new GetCheckByIdQuery(CheckId));
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateCheck")]
        public async Task<ActionResult<int>> InsertCheck([FromBody] CreateCheckCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("media")]
        public async Task<IActionResult> UploadMedia([FromForm] UploadCheckMediaCommand command)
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
        [Route("DeleteCheck")]
        public async Task<ActionResult> DeleteCheck([FromBody] DeleteCheckCommand delete)
        {
            var result = await _mediator.Send(delete);
            return Ok(result);
        }

    }
}