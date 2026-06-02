using domain.Contract.Repository;
using domain.Contract.Services;
using domain.Dtos;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
	public class DegreeService : IDegreeService
	{
		private readonly IDegreeRepository _repository;
		private readonly ILogger<DegreeService> _logger;

		public DegreeService(IDegreeRepository repository, ILogger<DegreeService> logger)
		{
			_repository = repository;
			_logger = logger;
		}

		public async Task<List<DegreeDto>> GetAllDegreesAsync(CancellationToken cancellationToken)
		{
			try
			{
				_logger.LogInformation("Getting all degrees");
				return await _repository.GetAllAsync(cancellationToken);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error getting all degrees");
				throw;
			}
		}
	}
}