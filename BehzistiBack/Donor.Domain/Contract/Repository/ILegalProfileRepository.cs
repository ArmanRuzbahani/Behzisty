using domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Contract.Repository
{
	public interface ILegalProfileRepository
	{
		Task<LegalProfileDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
		Task CreateAsync(LegalProfileDto dto, CancellationToken cancellationToken);
		Task UpdateAsync(LegalProfileDto dto, CancellationToken cancellationToken);
	}
}
