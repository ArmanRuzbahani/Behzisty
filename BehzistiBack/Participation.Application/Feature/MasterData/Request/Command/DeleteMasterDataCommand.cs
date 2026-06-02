using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.MasterData.Request.Command
{
    public sealed record DeleteMasterDataCommand
    (
        string EntityType,
        int Id
    ) : IRequest<BaseCommandResponse>;
}
