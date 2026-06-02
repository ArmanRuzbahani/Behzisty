using domain.Contract.Services;
using domain.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiBehzisti.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class RealDonorProfileController : ControllerBase
	{
		private readonly IRealDonorProfileService _service;

		public RealDonorProfileController(IRealDonorProfileService service)
		{
			_service = service;
		}
		[HttpGet("{id}")]
		public async Task<ActionResult<RealDonorProfileDto>> GetById(int id, CancellationToken cancellationToken)
		{
			var profile = await _service.GetProfileByIdAsync(id, cancellationToken);
			if (profile == null) return NotFound();
			return Ok(profile);
		}

		[HttpPost]
		public async Task<ActionResult> Create([FromBody] RealDonorProfileDto dto, CancellationToken cancellationToken)
		{
			await _service.CreateProfileAsync(dto, cancellationToken);
			return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
		}

		[HttpPut("{id}")]
		public async Task<ActionResult> Update(int id, [FromBody] RealDonorProfileDto dto, CancellationToken cancellationToken)
		{
			dto.Id = id;
			await _service.UpdateProfileAsync(dto, cancellationToken);
			return NoContent();
		}
	}
}
