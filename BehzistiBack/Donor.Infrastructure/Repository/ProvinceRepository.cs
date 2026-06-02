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
	public class ProvinceRepository : IProvinceRepository
	{
		private readonly AppDbContext _context;
		private readonly ILogger<ProvinceRepository> _logger;

		public ProvinceRepository(AppDbContext context, ILogger<ProvinceRepository> logger)
		{
			_context = context;
			_logger = logger;
		}

		public async Task<List<ProvinceDto>> GetAllAsync(CancellationToken cancellationToken)
		{
			try
			{
				var provinces = await _context.ProvinceTbls
					.Select(p => new ProvinceDto
					{
						Id = p.ProvinceId,
						Name = p.ProvinceName ?? string.Empty
					})
					.ToListAsync(cancellationToken);

				if (provinces == null || !provinces.Any())
				{
					_logger.LogWarning("No provinces found in database.");
					return new List<ProvinceDto>();
				}

				_logger.LogInformation("{Count} provinces retrieved successfully.", provinces.Count);
				return provinces;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error occurred while retrieving provinces.");
				throw;
			}
		}
	}
}
