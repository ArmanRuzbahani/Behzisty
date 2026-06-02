using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ShoppingCard.Request.Commands.DeleteShoppingCard
{

    public sealed record DeleteShoppingCardCommand(int ShoppingCardId) : IRequest<BaseCommandResponse>;
}


