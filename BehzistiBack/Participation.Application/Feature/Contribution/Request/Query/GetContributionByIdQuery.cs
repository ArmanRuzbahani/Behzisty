using MediatR;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Contribution.Request.Query
{
    public sealed record GetContributionByIdQuery(int ContributionId) : IRequest<ContributionBaseDto>;
}
