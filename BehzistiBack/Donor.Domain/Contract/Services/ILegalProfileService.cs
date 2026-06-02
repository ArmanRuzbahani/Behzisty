using domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Contract.Services
{
	public interface ILegalProfileService
	{
		Task<LegalProfileDto?> GetProfileByIdAsync(int id, CancellationToken cancellationToken);
		Task CreateProfileAsync(LegalProfileDto dto, CancellationToken cancellationToken);
		Task UpdateProfileAsync(LegalProfileDto dto, CancellationToken cancellationToken);
	}
}
