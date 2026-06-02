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
	public class DegreeRepository : IDegreeRepository
	{
		private readonly AppDbContext _context;
		private readonly ILogger<DegreeRepository> _logger;
		public DegreeRepository(AppDbContext context, ILogger<DegreeRepository> logger)
		{
			_context = context;
			_logger = logger;
		}

		public async Task<List<DegreeDto>> GetAllAsync(CancellationToken cancellationToken = default)
		{
			try
			{
				var result = await _context.DegreeTbls
					.AsNoTracking()
					.Select(d => new DegreeDto
					{
						Id = d.DegreeId,
						Name = d.Name ?? string.Empty
					})
					.ToListAsync(cancellationToken);

				_logger.LogDebug("Loaded {Count} degrees", result.Count);

				return result;
			}
			catch (OperationCanceledException)
			{
				_logger.LogDebug("Degree fetch cancelled by client");
				throw;
			}
			catch (Exception ex) when (ex is not OperationCanceledException)
			{
				_logger.LogError(ex, "Failed to retrieve degrees");
				throw;

			}
		}
	}
}
