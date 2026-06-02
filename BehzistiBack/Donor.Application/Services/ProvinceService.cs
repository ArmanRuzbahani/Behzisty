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
	public class ProvinceService : IProvinceService
	{
		private readonly IProvinceRepository _repository;
		private readonly ILogger<ProvinceService> _logger;

		public ProvinceService(IProvinceRepository repository, ILogger<ProvinceService> logger)
		{
			_repository = repository;
			_logger = logger;
		}

		public async Task<List<ProvinceDto>> GetAllProvincesAsync(CancellationToken cancellationToken)
		{
			try
			{
				var provinces = await _repository.GetAllAsync(cancellationToken);

				if (provinces == null || provinces.Count == 0)
				{
					_logger.LogWarning("ProvinceService: No provinces returned from repository.");
					return new List<ProvinceDto>();
				}

				_logger.LogInformation("ProvinceService: {Count} provinces retrieved successfully.", provinces.Count);
				return provinces;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "ProvinceService: Error retrieving provinces.");
				throw;
			}
		}
	}
}
