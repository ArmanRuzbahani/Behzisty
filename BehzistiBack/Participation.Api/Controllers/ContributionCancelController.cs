using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Contracts;
using Participation.Application.Feature.CashCard.Request.Commands.CreateCashCard;
using Participation.Application.Feature.CashCard.Request.Commands.DeleteCashCard;
using Participation.Application.Feature.CashCard.Request.Query;
using Participation.Application.Feature.ContributionCancel.Request.Command.ContributionsCancel;
using Participation.Application.Feature.ContributionCancel.Request.Query;
using Participation.Application.Responses;
using Participation.Domain.Entity;
using Participation.Domain.Models;
using Participation.Infrastructure.Repository;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/ContributionCancelRequest")]
    public class ContributionCancelController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ContributionCancelController> _logger;
        private readonly IMapper _mapper;
        private readonly IContributionCancelRepository _contributionCancelRepository;

        public ContributionCancelController(IMediator mediator, ILogger<ContributionCancelController> logger, IMapper _mapper, IContributionCancelRepository contributionCancelRepository)
        {
            _mediator = mediator;
            _logger = logger;
            _contributionCancelRepository = contributionCancelRepository;
        }
    
        //لیست درخواست ای در انتظار بررسی
        [HttpGet("pending")]
        public async Task<ActionResult<List<ContributionCancelRequestDto>>>GetPendingRequests()
        {
            var result = await _mediator.Send(new GetPendingCancelRequestsQuery());
            return Ok(result);
        }

        //لیست درخواست های لغو شده با جزئیات
        [HttpGet("{cancelRequestId}")]
        public async Task<ActionResult<ContributionCancelRequestDto>>GetDetail(int cancelRequestId)
        {
            var result = await _mediator.Send(new GetCancelRequestDetailQuery(cancelRequestId));
            return Ok(result);
        }

        [HttpPost]
        [Route("CtreateCancelRequest")]
        public async Task<ActionResult<int>> InsertCancelRequest([FromBody] CreateCancelRequestCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("approveCancelRequest")]
        public async Task<ActionResult<BaseCommandResponse>>ApproveCancelRequest([FromBody] ApproveCancelRequestCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("rejectCancelRequest")]
        public async Task<ActionResult<BaseCommandResponse>>RejectCancelRequest([FromBody] RejectCancelRequestCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

    }
}