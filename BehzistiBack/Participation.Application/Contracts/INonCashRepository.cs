using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface INonCashRepository
    {
        Task<NonCashTbl> GetNonCashById(int nonCashId);
        Task<IReadOnlyList<NonCashTbl>> GetAllNonCashs();
        Task<NonCashTbl> InsertNonCash(NonCashTbl nonCash);
        //Task<CashTbl> UpdateCash(CashTbl cash);
        Task<bool> DeleteNonCash(NonCashTbl nonCash);
    }
}
