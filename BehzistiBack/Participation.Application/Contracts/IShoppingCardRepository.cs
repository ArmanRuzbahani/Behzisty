using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IShoppingCardRepository
    {
        Task<ShoppingCardTbl> GetShoppingCardById(int shoppingCardId);
        Task<IReadOnlyList<ShoppingCardTbl>> GetAllShoppingCard();
        Task<ShoppingCardTbl> InsertShoppingCard(ShoppingCardTbl shoppingCard);
        //Task<CashTbl> UpdateCash(CashTbl cash);
        Task<bool> DeleteShoppingCard(ShoppingCardTbl shoppingCard);
        Task<IReadOnlyList<ShoppingTbl>> GetShopping();
    }
}
