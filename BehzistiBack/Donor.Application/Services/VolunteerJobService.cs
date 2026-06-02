using domain.Contract.Repository;
using domain.Contract.Services;
using domain.Dtos;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class VolunteerJobService : IVolunteerJobService
	{
		private readonly IVolunteerJobRepository _repository;
		private readonly ILogger<VolunteerJobService> _logger;

		public VolunteerJobService(IVolunteerJobRepository repository, ILogger<VolunteerJobService> logger)
		{
			_repository = repository;
			_logger = logger;
		}

		public async Task<List<VolunteerJobDto>> GetAllVolunteerJobsAsync(CancellationToken cancellationToken)
		{
			try
			{
				var jobs = await _repository.GetAllAsync(cancellationToken);

				if (jobs == null || jobs.Count == 0)
				{
					_logger.LogWarning("VolunteerJobService: No jobs returned from repository.");
					return new List<VolunteerJobDto>();
				}

				_logger.LogInformation("VolunteerJobService: {Count} jobs retrieved successfully.", jobs.Count);
				return jobs;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "VolunteerJobService: Error retrieving jobs.");
				throw;
			}
		}
	}
}
