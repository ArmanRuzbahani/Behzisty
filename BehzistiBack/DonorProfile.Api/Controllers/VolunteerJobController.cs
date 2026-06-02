using domain.Contract.Services;
using domain.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiBehzisti.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class VolunteerJobController : ControllerBase
	{
		private readonly IVolunteerJobService _service;
		private readonly ILogger<VolunteerJobController> _logger;

		public VolunteerJobController(IVolunteerJobService service, ILogger<VolunteerJobController> logger)
		{
			_service = service;
			_logger = logger;
		}
		[HttpGet]
		public async Task<ActionResult<List<VolunteerJobDto>>> GetAll(CancellationToken cancellationToken)
		{
			try
			{
				var jobs = await _service.GetAllVolunteerJobsAsync(cancellationToken);

				if (jobs == null || jobs.Count == 0)
				{
					_logger.LogWarning("VolunteerJobController: No volunteer jobs found.");
					return NotFound("No volunteer jobs available.");
				}

				return Ok(jobs);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "VolunteerJobController: Error retrieving volunteer jobs.");
				return StatusCode(500, "Internal server error");
			}
		}
	}
}
