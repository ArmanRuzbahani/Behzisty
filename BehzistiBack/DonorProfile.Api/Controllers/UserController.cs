using Application.Services;
using domain.Contract.Services;
using domain.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiDonorBehzisti.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class UserController : ControllerBase
	{
		private readonly IUserService _service;
		private readonly ILogger<UserController> _logger;

		public UserController(IUserService service, ILogger<UserController> logger)
		{
			_service = service;
			_logger = logger;
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken cancellationToken)
		{
			try
			{
				_logger.LogInformation("Getting User with Id: {Id}", id);

				var user = await _service.GetUserByIdAsync(id, cancellationToken);

				if (user == null)
				{
					_logger.LogWarning("User with Id: {Id} not found", id);
					return NotFound();
				}

				return Ok(user);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error getting User with Id: {Id}", id);
				return StatusCode(500, "Internal server error");
			}
		}
	}
}
