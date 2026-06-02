using Infrastrucur.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucur.Interface
{
	public interface ICityRepository
	{
		Task<IEnumerable<CityTbl>> GetAllCitiesAsync();
		Task<IEnumerable<CityTbl>> GetCitiesByProvinceAsync(int provinceId);
	}
}