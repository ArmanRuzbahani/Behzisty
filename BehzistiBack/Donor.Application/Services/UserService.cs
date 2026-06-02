using domain.Contract.Repository;
using domain.Contract.Services;
using domain.Dtos;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
	public class UserService : IUserService
	{
		private readonly IUserRepository _repository;
		private readonly ILogger<UserService> _logger;

		public UserService(IUserRepository repository, ILogger<UserService> logger)
		{
			_repository = repository;
			_logger = logger;
		}

		public async Task<UserDto?> GetUserByIdAsync(int userId, CancellationToken cancellationToken)
		{
			try
			{
				_logger.LogInformation("Getting User with Id: {UserId}", userId);
				return await _repository.GetByIdAsync(userId, cancellationToken);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error getting User with Id: {UserId}", userId);
				throw;
			}
		}
	}
}