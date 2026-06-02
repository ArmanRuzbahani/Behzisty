using MediatR;
using Participation.Application.Responses;

namespace Participation.Application.Feature.RegisterNeed.Queries
{
	public record GetAllRegisterNeedsQuery : IRequest<List<RegisterNeedDto>>;
}