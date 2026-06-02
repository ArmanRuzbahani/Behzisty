using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.NonCash.Request.Command.DeleteNonCash
{
    public sealed record DeleteNonCashCommand(int nonCashId) : IRequest<BaseCommandResponse>;
}
