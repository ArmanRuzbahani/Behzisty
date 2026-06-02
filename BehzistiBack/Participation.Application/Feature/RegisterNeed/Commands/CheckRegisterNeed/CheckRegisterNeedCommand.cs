using MediatR;
using Participation.Application.Responses;

namespace Participation.Application.Feature.RegisterNeed.Commands.CheckRegisterNeed
{
	public record CheckRegisterNeedCommand(
		int Id,
		int UserId
	) : IRequest<BaseCommandResponse>;
}