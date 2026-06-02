using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Payment.Request.Command.VerifyPayment
{
    public sealed record VerifyPaymentCommand
    (
        string Authority
    ) : IRequest<BaseCommandResponse>;
}
