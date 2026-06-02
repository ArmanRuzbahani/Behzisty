using domain.Contract.Repository;
using domain.Contract.Services;
using domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class LegalProfileService : ILegalProfileService
	{
		private readonly ILegalProfileRepository _repository;

		public LegalProfileService(ILegalProfileRepository repository)
		{
			_repository = repository;
		}

		public async Task<LegalProfileDto?> GetProfileByIdAsync(int id, CancellationToken cancellationToken)
		{
			return await _repository.GetByIdAsync(id, cancellationToken);
		}

		public async Task CreateProfileAsync(LegalProfileDto dto, CancellationToken cancellationToken)
		{
			await _repository.CreateAsync(dto, cancellationToken);
		}

		public async Task UpdateProfileAsync(LegalProfileDto dto, CancellationToken cancellationToken)
		{
			await _repository.UpdateAsync(dto, cancellationToken);
		}
	}
}
