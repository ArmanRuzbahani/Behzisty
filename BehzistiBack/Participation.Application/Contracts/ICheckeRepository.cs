using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface ICheckeRepository
    {
        Task<ReceivedCheckTbl> GetCheckById(int checkId);
        Task<IReadOnlyList<ReceivedCheckTbl>> GetAllCheck();
        Task<ReceivedCheckTbl> InsertCheck(ReceivedCheckTbl check);
        Task<bool> DeleteCheck(ReceivedCheckTbl check);
    }
}
