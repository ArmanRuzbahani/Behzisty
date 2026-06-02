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
    public class ShoppingCardRepository : GenericRepository<ShoppingCardTbl>, IShoppingCardRepository
    {
        private readonly ParticipationDbContext _context;
        private IMapper _mapper;
        public ShoppingCardRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<ShoppingCardTbl>> GetAllShoppingCard()
        {
            return await _context.ShoppingCardTbls
                .Include(x => x.ContributionBase)
                .ToListAsync();
        }

        public async Task<ShoppingCardTbl> GetShoppingCardById(int shoppingCardId)
        {
            return await _context.ShoppingCardTbls
                .Include(x => x.ContributionBase)
                .FirstOrDefaultAsync(x => x.ShoppingCardID == shoppingCardId);
        }

        public async Task<ShoppingCardTbl> InsertShoppingCard(ShoppingCardTbl shoppingCard)
        {
            try
            {
                _context.Add(shoppingCard);
                await _context.SaveChangesAsync();
                return shoppingCard;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> DeleteShoppingCard(ShoppingCardTbl shoppingCard)
        {
            try
            {
                var data = _context.ShoppingCardTbls.Find(shoppingCard.ShoppingCardID);
                _context.Remove(data);
                await _context.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public  async Task<IReadOnlyList<ShoppingTbl>> GetShopping()
        {
            return await _context.Set<ShoppingTbl>().AsNoTracking().ToListAsync();
        }
    }
}
