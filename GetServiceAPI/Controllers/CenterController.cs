using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Infrastrucur.Interface;

namespace GetServiceAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CenterController : ControllerBase
	{
		private readonly ICenterRepository _centerRepository;

		public CenterController(ICenterRepository centerRepository)
		{
			_centerRepository = centerRepository;
		}

		[HttpGet("all")]
		public async Task<IActionResult> GetAllCenters()
		{
			var centers = await _centerRepository.GetAllCentersAsync();
			return Ok(centers);
		}
	}
}