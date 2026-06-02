using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Check.Request.Command.DeleteCheck
{

    public sealed record DeleteCheckCommand(int CheckId) : IRequest<BaseCommandResponse>;
}
