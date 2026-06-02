using Participation.Domain.Entity;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IContributionService
    {
        Task<ContributionBaseTbl> CreateAsync(CreateContributionDto dto,CancellationToken cancellationToken);
        Task UpdateContribution(ContributionBaseTbl contribution);
        Task FinalizeReceiptContributionAsync(ContributionBaseTbl contribution);
    }
}
