using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.MasterData.Request.Command
{
    public sealed record CreateMasterDataCommand
    (
        string EntityType, //نام جدول (مثلاً "CampaignGoalItem" یا "Measurement")
        string Title
    ):IRequest<BaseCommandResponse>;
}
