using domain.Contract.Services;
using domain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ApiBehzisti.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class LegalProfileController : ControllerBase
	{
		private readonly ILegalProfileService _service;
		private readonly ILogger<LegalProfileController> _logger;

		public LegalProfileController(ILegalProfileService service, ILogger<LegalProfileController> logger)
		{
			_service = service;
			_logger = logger;
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<LegalProfileDto>> GetById(int id, CancellationToken cancellationToken)
		{
			try
			{
				_logger.LogInformation("Getting LegalProfile with Id: {Id}", id);

				var profile = await _service.GetProfileByIdAsync(id, cancellationToken);

				if (profile == null)
				{
					_logger.LogWarning("LegalProfile with Id: {Id} not found", id);
					return NotFound();
				}

				_logger.LogInformation("LegalProfile with Id: {Id} retrieved successfully", id);
				return Ok(profile);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error getting LegalProfile with Id: {Id}", id);
				return StatusCode(500, "Internal server error");
			}
		}

		[HttpPost]
		public async Task<ActionResult> Create([FromBody] LegalProfileDto dto, CancellationToken cancellationToken)
		{
			try
			{
				await _service.CreateProfileAsync(dto, cancellationToken);
				return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { error = ex.Message, innerError = ex.InnerException?.Message });
			}
		}

		[HttpPut("{id}")]
		public async Task<ActionResult> Update(int id, [FromBody] LegalProfileDto dto, CancellationToken cancellationToken)
		{
			try
			{
				_logger.LogInformation("Updating LegalProfile with Id: {Id}", id);

				if (dto == null)
				{
					_logger.LogWarning("Update request body is null for Id: {Id}", id);
					return BadRequest("Request body cannot be null");
				}

				if (id != dto.Id)
				{
					_logger.LogWarning("Id mismatch. Route Id: {RouteId}, DTO Id: {DtoId}", id, dto.Id);
					return BadRequest("Id mismatch");
				}

				await _service.UpdateProfileAsync(dto, cancellationToken);

				_logger.LogInformation("LegalProfile with Id: {Id} updated successfully", id);
				return NoContent();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error updating LegalProfile with Id: {Id}", id);
				return StatusCode(500, "Internal server error");
			}
		}
	}
}