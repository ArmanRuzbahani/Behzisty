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
    public class USSDRepository : GenericRepository<USSDTbl>, IUSSDRepository
    {
        private readonly ParticipationDbContext _context;
        private IMapper _mapper;
        public USSDRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<USSDTbl>> GetAllUSSSDs()
        {
            return await _context.USSDTbls
              .Include(x => x.ContributionBase)
              .ToListAsync();
        }

        public async Task<USSDTbl> GetUSSDById(int ussdId)
        {
            return await _context.USSDTbls
                .Include(x => x.ContributionBase)
                .FirstOrDefaultAsync(x => x.UssdID == ussdId);
        }

        public async Task<USSDTbl> InsertUSSD(USSDTbl ussd)
        {
            try
            {
                _context.Add(ussd);
                await _context.SaveChangesAsync();
                return ussd;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> DeleteUSSD(USSDTbl ussd)
        {
            try
            {
                var data = _context.USSDPaymentTbls.Find(ussd.UssdID);
                _context.Remove(data);
                await _context.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<USSDPaymentTbl>> InsertUSSDPaymentss(List<USSDPaymentTbl> ussd)
        {
            try
            {
                await _context.USSDPaymentTbls.AddRangeAsync(ussd);
                await _context.SaveChangesAsync();
                return ussd;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<IReadOnlyList<USSDPaymentMethodTbl>> GetAllUSSDPaymentMethod()
        {
            return await _context.Set<USSDPaymentMethodTbl>().AsNoTracking().ToListAsync();
        }

    }
}
