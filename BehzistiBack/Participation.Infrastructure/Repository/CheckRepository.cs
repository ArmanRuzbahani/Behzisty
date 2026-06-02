using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Participation.Application.Contracts;
using Participation.Domain.DbContext;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Infrastructure.Repository
{
    public class CheckRepository : GenericRepository<ReceivedCheckTbl>,ICheckeRepository
    {
        private readonly ParticipationDbContext _context;
        private IMapper _mapper;

        public CheckRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IReadOnlyList<ReceivedCheckTbl>> GetAllCheck()
        {
            return await _context.ReceivedCheckTbls
                .Include(x => x.ContributionBase)
                .ToListAsync();
        }

        public async Task<ReceivedCheckTbl> GetCheckById(int checkId)
        {
            return await _context.ReceivedCheckTbls
                .Include(x => x.ContributionBase)
                .FirstOrDefaultAsync(x => x.ReceivedCheckID == checkId);
        }

        public async Task<ReceivedCheckTbl> InsertCheck(ReceivedCheckTbl check)
        {
            try
            {
                _context.Add(check);
                await _context.SaveChangesAsync();
                return check;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> DeleteCheck(ReceivedCheckTbl check)
        {
            try
            {
                var data = _context.ReceivedCheckTbls.Find(check.ReceivedCheckID);
                _context.Remove(data);
                await _context.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<IReadOnlyList<BankTbl>> GetBank()
        {
            return await _context.Set<BankTbl>().AsNoTracking().ToListAsync();
        }
    }
}
