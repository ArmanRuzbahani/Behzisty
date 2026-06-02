using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.CashCard.Request.Commands.DeleteCashCard;
using Participation.Application.Feature.Contribution.Request.Command.CreateContribution;
using Participation.Application.Feature.Contribution.Request.Query;
using Participation.Domain.Entity;
using Participation.Domain.Models;

namespace Participation.Api.Controllers
{
    [ApiController]
    [Route("api/Contribution")]

    public class ContributionBaseController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ContributionBaseController> _logger;
        private readonly IContributionBaseRepository _contributionBaseRepository;
        private readonly IMapper _mapper;


        public ContributionBaseController(IMediator mediator, ILogger<ContributionBaseController> logger, IContributionBaseRepository contributionBaseRepository, IMapper mapper)
        {
            _mediator = mediator;
            _logger = logger;
            _contributionBaseRepository = contributionBaseRepository;
            _mapper = mapper;
        }

        [HttpGet("contributions")]
        public async Task<ActionResult<ContributionBaseDto>> GetAllContribution()
        {
            var result = await _mediator.Send(new GetAllContributionsQuery());
            return Ok(result);
        }

        [HttpGet("{ContributionId}")]
        public async Task<ActionResult<ContributionBaseDto>> GetContributionById(int ContributionId)
        {
            var result = await _mediator.Send(new GetContributionByIdQuery(ContributionId));
            return Ok(result);
        }

        //[HttpPost]
        //[Route("CreateContribution")]
        //public async Task<ActionResult<int>> InsertContribution([FromBody] CreateContributionCommand command)
        //{
        //    var result = await _mediator.Send(command);
        //    return Ok(result);
        //}



        [HttpGet("CashTypeContribution")]
        public async Task<ActionResult<IReadOnlyList<CashTypeTbl>>> GetAllCashType()
        {
            var result = await _contributionBaseRepository.GetAllCashType();
            var dtos = _mapper.Map<IReadOnlyList<CashTypeDto>>(result);
            return Ok(dtos);
                
        }

        [HttpGet("ContributionPurpose")]
        public async Task<ActionResult<IReadOnlyList<ContributionPurposeTbl>>> GetAllContributionPurpose()
        {
            var result = await _contributionBaseRepository.GetAllContributionPurpose();
            var dtos = _mapper.Map<IReadOnlyList<ContributionPurposeDto>>(result);
            return Ok(dtos);

        }

        //فعلا برای اینکه Verifypayment بتونه اطلاعات رو توی دیتابیس آپدیت کنه ماupdateContribution  رو در ریپازیتوری گذاشتیم . بعدا ک خواستیم به ادمین دسترسی آپدیت درگاه پرداخت بدیم کنترلر رو هم میسازیم. 

    }
}
