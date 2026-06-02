using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.USSD.Request.Commands.DeleteUSSD
{
    public sealed record DeleteUSSDCommand(int UssdId) : IRequest<BaseCommandResponse>;
}
