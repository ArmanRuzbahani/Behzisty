using domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Contract.Repository
{
	public interface IDegreeRepository
	{
		Task<List<DegreeDto>> GetAllAsync(CancellationToken cancellationToken);
	}
}
