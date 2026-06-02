using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IContributionCancelRepository
    {
        Task<ContributionCancelRequestTbl?> GetCancelRequestById(int cancelRequestId);
        Task<List<ContributionCancelRequestTbl>> GetPendingRequestsByRole(int roleId);
        Task<ContributionCancelRequestTbl> CreateCancelRequest(ContributionCancelRequestTbl entity);
        Task UpdateCancelRequest(ContributionCancelRequestTbl entity);
        Task<List<ContributionCancelHistoryTbl>> GetRequestHistories(int cancelRequestId);
        Task InsertrequestHistory(ContributionCancelHistoryTbl history);
    }
}
