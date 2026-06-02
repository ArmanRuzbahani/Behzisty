using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ContributionCancel.Request.Command.PaymentCancel
{
    public sealed record CreatePaymentCancelRequestCommand
    (
        int ContributionBaseID,
        string Description,
        int UserID
    ) : IRequest<BaseCommandResponse>;
}
