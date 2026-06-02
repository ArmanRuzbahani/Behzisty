using MediatR;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ContributionCancel.Request.Query
{
    public sealed record GetCancelRequestDetailQuery(int CancelRequestID) : IRequest<ContributionCancelRequestDto>;
}
