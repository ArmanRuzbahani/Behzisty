using domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Contract.Repository
{
	public interface ICityRepository
	{
		Task<List<CityDto>> GetAllAsync(CancellationToken cancellationToken);
		Task<List<CityDto>> GetByProvinceIdAsync(int provinceId, CancellationToken cancellationToken);
	}
}
