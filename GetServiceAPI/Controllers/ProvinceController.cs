using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Infrastrucur.Interface;
namespace GetServiceAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProvinceController : ControllerBase
	{
		private readonly IProvinceRepository _provinceRepository;

		public ProvinceController(IProvinceRepository provinceRepository)
		{
			_provinceRepository = provinceRepository;
		}

		[HttpGet("all")]
		public async Task<IActionResult> GetAllProvinces()
		{
			var provinces = await _provinceRepository.GetAllProvincesAsync();
			return Ok(provinces);
		}
	}
}
