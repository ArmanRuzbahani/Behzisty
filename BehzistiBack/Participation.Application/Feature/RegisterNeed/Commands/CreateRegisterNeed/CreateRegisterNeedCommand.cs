using MediatR;
using Participation.Application.Responses;

namespace Participation.Application.Feature.RegisterNeed.Commands.CreateRegisterNeed
{
	public record CreateRegisterNeedCommand(
		int CenterName,
		int ProvinceId,
		int CityId,
		int MainCategoryId,
		int SecondSubcategoryId,
		int ThirdSubcategoryId,
		string? ProductName
	) : IRequest<BaseCommandResponse>;
}