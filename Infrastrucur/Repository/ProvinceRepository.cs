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
	public class ProvinceRepository : IProvinceRepository
	{
		private readonly BehzistiContext _context;

		public ProvinceRepository(BehzistiContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<ProvinceTbl>> GetAllProvincesAsync()
		{
			return await _context.ProvinceTbls.ToListAsync();
		}

		public Task<ProvinceTbl?> GetProvinceByIdAsync(int id)
		{
			throw new NotImplementedException();
		}
	}
}

