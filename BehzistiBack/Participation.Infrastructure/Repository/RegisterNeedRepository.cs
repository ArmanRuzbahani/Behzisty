using Microsoft.EntityFrameworkCore;
using Participation.Application.Contracts;
using Participation.Domain.DbContext;
using Participation.Domain.Models;

namespace Participation.Infrastructure.Repository
{
	public class RegisterNeedRepository : IRegisterNeedRepository
	{
		private readonly ParticipationDbContext _context;

		public RegisterNeedRepository(ParticipationDbContext context)
		{
			_context = context;
		}

		public async Task<List<RegisterNeedTbl>> GetAllAsync()
		{
			return await _context.RegisterNeedTbls.ToListAsync();
		}

		public async Task<RegisterNeedTbl?> GetByIdAsync(int id)
		{
			return await _context.RegisterNeedTbls.FindAsync(id);
		}

		public async Task<RegisterNeedTbl> InsertAsync(RegisterNeedTbl entity)
		{
			entity.CreatedAt = DateTime.Now;
			entity.IsCheckByExpert = false;
			await _context.RegisterNeedTbls.AddAsync(entity);
			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<RegisterNeedTbl> UpdateAsync(RegisterNeedTbl entity)
		{
			_context.RegisterNeedTbls.Update(entity);
			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var entity = await GetByIdAsync(id);
			if (entity == null) return false;

			_context.RegisterNeedTbls.Remove(entity);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> CheckByExpertAsync(int id, bool isCheckByExpert)
		{
			var entity = await GetByIdAsync(id);
			if (entity == null) return false;

			entity.IsCheckByExpert = isCheckByExpert;
			await _context.SaveChangesAsync();
			return true;
		}
	}
}