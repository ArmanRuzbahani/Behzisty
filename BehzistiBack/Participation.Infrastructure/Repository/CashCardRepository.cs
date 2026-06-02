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
    public class CashCardRepository : GenericRepository<CashCardTbl>, ICashCardRepository
    {

        private readonly ParticipationDbContext _context;
        private IMapper _mapper;

        public CashCardRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<CashCardTbl>> GetAllCards()
        {
            return await _context.CashCardTbls
                .Include(x => x.ContributionBase)
                .ToListAsync();
        }

        public async Task<CashCardTbl> GetCashCardById(int cashcardId)
        {
            return await _context.CashCardTbls
                .Include(x => x.ContributionBase)
                .FirstOrDefaultAsync(x => x.CashCardID == cashcardId);
        }

        public async Task<CashCardTbl> InsertCashCard(CashCardTbl cashcard)
        {
            try
            {
                _context.Add(cashcard);
                await _context.SaveChangesAsync();
                return cashcard;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> DeleteCashCard(CashCardTbl cashcard)
        {
            try
            {
                var data = _context.CashCardTbls.Find(cashcard.CashCardID);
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
