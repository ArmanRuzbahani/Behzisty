using domain.Contract.Repository;
using domain.Dtos;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
	public class VolunteerJobRepository : IVolunteerJobRepository
	{
		private readonly AppDbContext _context;
		private readonly ILogger<VolunteerJobRepository> _logger;

		public VolunteerJobRepository(AppDbContext context, ILogger<VolunteerJobRepository> logger)
		{
			_context = context;
			_logger = logger;
		}

		public async Task<List<VolunteerJobDto>> GetAllAsync(CancellationToken cancellationToken)
		{
			try
			{
				var jobs = await _context.VolunteerJobTbls
					.Select(v => new VolunteerJobDto
					{
						Id = v.VolunteerJobId,
						Name = v.Name ?? string.Empty
					})
					.ToListAsync(cancellationToken);

				if (jobs == null || !jobs.Any())
				{
					_logger.LogWarning("No Volunteer Jobs found in database.");
					return new List<VolunteerJobDto>();
				}

				_logger.LogInformation("{Count} Volunteer Jobs retrieved successfully.", jobs.Count);
				return jobs;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error occurred while retrieving Volunteer Jobs.");
				throw;
			}
		}
	}
}
