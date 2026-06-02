using domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Contract
{
	public interface IRealDonorProfileRepository
	{
		Task<RealDonorProfileDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
		Task CreateAsync(RealDonorProfileDto profileDto, CancellationToken cancellationToken);
		Task UpdateAsync(RealDonorProfileDto profileDto, CancellationToken cancellationToken);
	}
}
