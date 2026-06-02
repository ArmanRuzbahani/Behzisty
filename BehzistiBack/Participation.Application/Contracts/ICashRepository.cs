using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IChashRepository
    {
        Task<CashTbl> GetCashById(int cashId);
        Task<IReadOnlyList<CashTbl>> GetAllCashs();
        Task<CashTbl> InsertCash(CashTbl cash);
        //Task<CashTbl> UpdateCash(CashTbl cash);
        Task<bool> DeleteCash(CashTbl cash);
    }
}
