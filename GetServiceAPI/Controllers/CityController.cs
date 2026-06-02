using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Infrastrucur.Interface;

namespace GetServiceAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CityController : ControllerBase
	{
		private readonly ICityRepository _cityRepository;

		public CityController(ICityRepository cityRepository)
		{
			_cityRepository = cityRepository;
		}

		[HttpGet("all")]
		public async Task<IActionResult> GetAllCities()
		{
			var cities = await _cityRepository.GetAllCitiesAsync();
			return Ok(cities);
		}
		[HttpGet("by-province/{provinceId}")]
		public async Task<IActionResult> GetCitiesByProvince(int provinceId)
		{
			var cities = await _cityRepository.GetCitiesByProvinceAsync(provinceId);
			if (cities == null || !cities.Any())
				return NotFound($"No cities found for province Id {provinceId}");

			return Ok(cities);
		}
	}
}