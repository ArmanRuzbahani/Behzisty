using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IContributionBaseRepository
    {
        Task<ContributionBaseTbl> GetContributionById(int contributionid);
        Task<IReadOnlyList<ContributionBaseTbl>> GetAllContributions(int? userId = null);
        Task<ContributionBaseTbl> InsertContribution(ContributionBaseTbl contribution);
        Task<ContributionBaseTbl> UpdateContribution(ContributionBaseTbl contribution);
        Task<bool> DeleteContribution(int contributionId);
        Task<IReadOnlyList<CashTypeTbl>> GetAllCashType();
        Task<IReadOnlyList<ContributionPurposeTbl>> GetAllContributionPurpose();
        Task<long> GetNextReceiptSequence();

    }
}
