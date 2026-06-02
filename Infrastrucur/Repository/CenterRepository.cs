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
	public class CenterRepository : ICenterRepository
	{
		private readonly BehzistiContext _context;

		public CenterRepository(BehzistiContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<CenterTbl>> GetAllCentersAsync()
		{
			return await _context.CenterTbls.ToListAsync();
		}

		public Task<CenterTbl?> GetCenterByIdAsync(int id)
		{
			throw new NotImplementedException();
		}
	}
}
