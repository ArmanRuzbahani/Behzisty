using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Cash.Request.Commands.DeleteCash
{
    public sealed record DeleteCashCommand(int CashId) : IRequest<BaseCommandResponse>;
}
