using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign;
using Participation.Application.Feature.Campaign.Request.Commands.DeleteCampaign;
//using Participation.Application.Feature.Campaign.Request.Commands.UpdateCampaign;
using Participation.Application.Feature.Campaign.Request.Query;
using Participation.Application.Feature.File.Request.Command.DeleteFile;
using Participation.Application.Feature.File.Request.Command.UploadFile;
using Participation.Application.Feature.File.Request.Query;
using Participation.Application.Responses;
using Participation.Domain.Entity;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<FileController> _logger;

        public FileController(IMediator mediator, ILogger<FileController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("{fileId}")]
        public async Task<ActionResult<FileDto>> GetFileById(int fileId)
        {
            var result = await _mediator.Send(new GetFileByIdQuery(fileId));
            return Ok(result);
        }

        [HttpPost("UploadFile")]
        public async Task<ActionResult<BaseCommandResponse>> UploadFile([FromForm] UploadFileCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }


        [HttpDelete]
        [Route("DeleteFile/{FileId}")]
        public async Task<ActionResult<BaseCommandResponse>> DeleteFile(int FileId)
        {
            var result = await _mediator.Send(new DeleteFileCommand(FileId));
            return Ok(result);
        }
    }
}

