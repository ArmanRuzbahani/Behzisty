using domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Contract.Services
{
	public interface IRealDonorProfileService
	{
		Task<RealDonorProfileDto?> GetProfileByIdAsync(int id, CancellationToken cancellationToken);
		Task CreateProfileAsync(RealDonorProfileDto dto, CancellationToken cancellationToken);
		Task UpdateProfileAsync(RealDonorProfileDto dto, CancellationToken cancellationToken);
	}
}
