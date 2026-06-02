using MediatR;
using Microsoft.AspNetCore.Http;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ContributionCancel.Request.Command.ContributionsCancel
{
    public sealed record CreateCancelRequestCommand
    (
        int ContributionBaseID,
        int UserID,//بعد که توی فرانت توکن گرفت این رو حذف کن
        int CancelReasonID,
        string? RequestDescription
    ) : IRequest<BaseCommandResponse>;

}
