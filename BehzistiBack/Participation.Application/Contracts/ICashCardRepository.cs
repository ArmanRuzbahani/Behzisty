using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface ICashCardRepository
    {
        Task<CashCardTbl> GetCashCardById(int cashcardId);
        Task<IReadOnlyList<CashCardTbl>> GetAllCards();
        Task<CashCardTbl> InsertCashCard(CashCardTbl cashcard);
        //Task<CashTbl> UpdateCash(CashTbl cash);
        Task<bool> DeleteCashCard(CashCardTbl cashcard);
        Task<IReadOnlyList<BankTbl>> GetBank();
    }
}
