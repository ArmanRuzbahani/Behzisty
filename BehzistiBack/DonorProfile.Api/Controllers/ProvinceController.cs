using domain.Contract.Services;
using domain.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiBehzisti.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProvinceController : ControllerBase
	{
		private readonly IProvinceService _service;
		private readonly ILogger<ProvinceController> _logger;

		public ProvinceController(IProvinceService service, ILogger<ProvinceController> logger)
		{
			_service = service;
			_logger = logger;
		}
		[HttpGet]
		public async Task<ActionResult<List<ProvinceDto>>> GetAll(CancellationToken cancellationToken)
		{
			try
			{
				var provinces = await _service.GetAllProvincesAsync(cancellationToken);

				if (provinces == null || provinces.Count == 0)
				{
					_logger.LogWarning("ProvinceController: No provinces found.");
					return NotFound("No provinces available.");
				}

				return Ok(provinces);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "ProvinceController: Error retrieving provinces.");
				return StatusCode(500, "Internal server error");
			}
		}
	}
}
