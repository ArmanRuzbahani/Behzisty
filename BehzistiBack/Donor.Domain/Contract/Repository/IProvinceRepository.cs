using domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Contract.Repository
{
	public interface IProvinceRepository
	{
		Task<List<ProvinceDto>> GetAllAsync(CancellationToken cancellationToken);
	}
}
