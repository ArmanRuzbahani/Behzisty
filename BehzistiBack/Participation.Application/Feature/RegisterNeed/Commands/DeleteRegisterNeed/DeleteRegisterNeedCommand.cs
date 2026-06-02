using MediatR;
using Participation.Application.Responses;

namespace Participation.Application.Feature.RegisterNeed.Commands.DeleteRegisterNeed
{
	public record DeleteRegisterNeedCommand(int Id) : IRequest<BaseCommandResponse>;
}