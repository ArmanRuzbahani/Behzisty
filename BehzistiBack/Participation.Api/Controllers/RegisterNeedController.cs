using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Feature.RegisterNeed.Commands.CheckRegisterNeed;
using Participation.Application.Feature.RegisterNeed.Commands.CreateRegisterNeed;
using Participation.Application.Feature.RegisterNeed.Commands.DeleteRegisterNeed;
using Participation.Application.Feature.RegisterNeed.Queries;
using Participation.Application.Responses;

namespace Participation.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class RegisterNeedController : ControllerBase
	{
		private readonly IMediator _mediator;

		public RegisterNeedController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpGet]
		public async Task<ActionResult<List<RegisterNeedDto>>> GetAll()
		{
			var result = await _mediator.Send(new GetAllRegisterNeedsQuery());
			return Ok(result);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<RegisterNeedDto>> GetById(int id)
		{
			var result = await _mediator.Send(new GetRegisterNeedByIdQuery(id));
			if (result == null)
				return NotFound();
			return Ok(result);
		}

		[HttpPost]
		public async Task<ActionResult<BaseCommandResponse>> Create([FromBody] CreateRegisterNeedCommand command)
		{
			var result = await _mediator.Send(command);
			return Ok(result);
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<BaseCommandResponse>> Delete(int id)
		{
			var result = await _mediator.Send(new DeleteRegisterNeedCommand(id));
			return Ok(result);
		}

		[HttpPut("Check/{id}")]
		public async Task<ActionResult<BaseCommandResponse>> CheckByExpert(int id, [FromBody] int userId)
		{
			var result = await _mediator.Send(new CheckRegisterNeedCommand(id, userId));
			return Ok(result);
		}
	}
}