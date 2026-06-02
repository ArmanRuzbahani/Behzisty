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
    public class NonCashRepository : GenericRepository<CashTbl>, INonCashRepository
    {
        private readonly ParticipationDbContext _context;
        private IMapper _mapper;

        public NonCashRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<NonCashTbl>> GetAllNonCashs()
        {
            return await _context.NonCashTbls
                .Include(x => x.ContributionBase)
                .ToListAsync();
        }

        public async Task<NonCashTbl> GetNonCashById(int nonCashId)
        {
            return await _context.NonCashTbls
                   .Include(x => x.ContributionBase)
                   .FirstOrDefaultAsync(x => x.NonCashID == nonCashId);
        }

        public async Task<NonCashTbl> InsertNonCash(NonCashTbl nonCash)
        {
            try
            {
                _context.Add(nonCash);
                await _context.SaveChangesAsync();
                return nonCash;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> DeleteNonCash(NonCashTbl nonCash)
        {
            try
            {
                var data = _context.NonCashTbls.Find(nonCash.NonCashID);
                _context.Remove(data);
                await _context.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
