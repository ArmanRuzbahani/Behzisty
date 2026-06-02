using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.CashCard.Request.Commands.DeleteCashCard
{

    public sealed record DeleteCashCardCommand(int CashCardId) : IRequest<BaseCommandResponse>;
}
