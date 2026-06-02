using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign;
using Participation.Application.Feature.Campaign.Request.Commands.DeleteCampaign;
using Participation.Application.Feature.Campaign.Request.Commands.UploadCampaignMedia;


//using Participation.Application.Feature.Campaign.Request.Commands.UpdateCampaign;
using Participation.Application.Feature.Campaign.Request.Query;
using Participation.Domain.Entity;
using Participation.Domain.Models;
using System.Net;
using System.Text.Json;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/Campaign")]
    public class CampaignController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CampaignController> _logger;
        private readonly IMapper _mapper;
        private readonly ICampaignRepository _campaignRepository;


        public CampaignController(IMediator mediator, ILogger<CampaignController> logger, IMapper mapper, ICampaignRepository campaignRepository)
        {
            _mediator = mediator;
            _logger = logger;
            _mapper = mapper;
            _campaignRepository = campaignRepository;
        }

        [HttpGet]
        public async Task<ActionResult<CampaignDto>> GetAllCampaigns()
        {
            var result = await _mediator.Send(new GetAllCampaignsQuery());
            return Ok(result);
        }

        [HttpGet("{campaignId}")]
        public async Task<ActionResult<CampaignDto>> GetCampaignById(int campaignId)
        {
            var result = await _mediator.Send(new GetCampaignByIdQuery(campaignId));
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateCampaign")]
        public async Task<IActionResult> CreateCampaign([FromBody] CreateCampaignCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("media")]
        public async Task<IActionResult> UploadMedia([FromForm] UploadCampaignMediaCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        //[HttpPut]
        //[Route("UpdateCampaign")]
        //public async Task<ActionResult<int>> UpdateCampaign([FromForm] UpdateCampaignCommand command)
        //{
        //    var result = await _mediator.Send(command);
        //    return Ok(result);
        //}

        [HttpDelete]
        [Route("DeleteCampaign")]
        public async Task<ActionResult> DeleteCampaign([FromBody] DeleteCampaignCommand delete)
        {
            var result = await _mediator.Send(delete);
            return Ok(result);
        }

        [HttpGet("CampaignGoalItem")]
        public async Task<ActionResult<IReadOnlyList<CampaignGoalItemTbl>>> GetAllCampaignGoalItem()
        {
            var result = await _campaignRepository.GetAllCampaignGoalItem();
            var dtos = _mapper.Map<IReadOnlyList<CampaignGoalItemDto>>(result);
            return Ok(dtos);

        }

    }
}
