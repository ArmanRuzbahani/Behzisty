using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ContributionCancel.Request.Command.ContributionsCancel
{
    public sealed record ApproveCancelRequestCommand
    (
        int CancelRequestID,
        int UserID//بعد که توی فرانت توکن گرفت این رو حذف کن
    ) : IRequest<BaseCommandResponse>;
}
