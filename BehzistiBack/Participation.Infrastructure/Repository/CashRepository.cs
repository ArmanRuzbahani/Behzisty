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
    public class CashRepository : GenericRepository<CashTbl>, IChashRepository
    {
        private readonly ParticipationDbContext _context;
        private IMapper _mapper;

        public CashRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CashTbl> GetCashById(int cashId)
        {
            return await _context.CashTbls
                .Include(x => x.ContributionBase)
                .FirstOrDefaultAsync(x => x.CashID == cashId);
        }
    

        public async Task<IReadOnlyList<CashTbl>> GetAllCashs()
        {
            return await _context.CashTbls
                .Include(x => x.ContributionBase)
                .ToListAsync();
        }

        public async Task<CashTbl> InsertCash(CashTbl cash)
        {
            try
            {
                _context.Add(cash);
                await _context.SaveChangesAsync();
                return cash;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        //public async Task<CashTbl> UpdatePaymentAttempt(CashTbl cash)
        //{
        //    try
        //    {
        //        _context.Update(cash);
        //        await _context.SaveChangesAsync();
        //        return cash;
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}
        public async Task<bool> DeleteCash(CashTbl cash)
        {
            try
            {
                var data = _context.CashTbls.Find(cash.CashID);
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
