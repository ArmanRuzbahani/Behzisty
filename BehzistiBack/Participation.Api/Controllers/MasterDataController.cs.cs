//using AutoMapper;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;
//using Participation.Application.Feature.MasterData.Request.Command;
//using Participation.Application.Responses;

//namespace Participation.Api.Controllers
//{
//    [Route("api/MasterData")]
//    [ApiController]
//    public class MasterDataController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public MasterDataController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }

//        [HttpPost]
//        public async Task<ActionResult<BaseCommandResponse>> AddItem([FromBody] CreateMasterDataCommand command)
//        {
//            var result = await _mediator.Send(command);

//            if (!result.Success)
//            {
//                return BadRequest(result);
//            }
//            return Ok(result);

//        }

//        [HttpDelete]
//        public async Task<ActionResult<BaseCommandResponse>> DeleteItem([FromBody] DeleteMasterDataCommand command)
//        {
//            var result = await _mediator.Send(command);

//            if (!result.Success)
//            {
//                return BadRequest(result);
//            }

//            return Ok(result);
//        }
//    }
//}
