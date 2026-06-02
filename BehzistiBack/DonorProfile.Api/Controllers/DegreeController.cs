using domain.Contract.Services;
using domain.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiBehzisti.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class DegreeController : ControllerBase
	{
		private readonly IDegreeService _service;

		public DegreeController(IDegreeService service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<ActionResult<List<DegreeDto>>> GetAll(CancellationToken cancellationToken)
		{
			var degrees = await _service.GetAllDegreesAsync(cancellationToken);
			return Ok(degrees);
		}
	}
}
