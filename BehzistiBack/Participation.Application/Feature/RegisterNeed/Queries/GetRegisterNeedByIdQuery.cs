using MediatR;
using Participation.Application.Responses;

namespace Participation.Application.Feature.RegisterNeed.Queries
{
	public record GetRegisterNeedByIdQuery(int Id) : IRequest<RegisterNeedDto?>;
}