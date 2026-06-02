using domain.Contract;
using domain.Contract.Services;
using domain.Dtos;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Services
{
	public class RealDonorProfileService : IRealDonorProfileService
	{
		private readonly IRealDonorProfileRepository _repository;

		public RealDonorProfileService(IRealDonorProfileRepository repository)
		{
			_repository = repository;
		}
		public async Task<RealDonorProfileDto?> GetProfileByIdAsync(int id, CancellationToken cancellationToken)
		{
			return await _repository.GetByIdAsync(id, cancellationToken);
		}

		public async Task CreateProfileAsync(RealDonorProfileDto dto, CancellationToken cancellationToken)
		{
			await _repository.CreateAsync(dto, cancellationToken);
		}

		public async Task UpdateProfileAsync(RealDonorProfileDto dto, CancellationToken cancellationToken)
		{
			await _repository.UpdateAsync(dto, cancellationToken);
		}
	}
}