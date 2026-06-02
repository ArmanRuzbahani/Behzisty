using Infrastrucur.Interface;
using Infrastrucur.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucur.Repository
{
	public class CityRepository : ICityRepository
	{
		private readonly BehzistiContext _context;

		public CityRepository(BehzistiContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<CityTbl>> GetAllCitiesAsync()
		{
			return await _context.CityTbls.ToListAsync();
		}
		public async Task<IEnumerable<CityTbl>> GetCitiesByProvinceAsync(int provinceId)
		{
			return await _context.CityTbls
				.Where(c => c.CountryId == provinceId)
				.ToListAsync();
		}

		public Task<CityTbl?> GetCityByIdAsync(int id)
		{
			throw new NotImplementedException();
		}
	}

}
