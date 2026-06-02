using FluentValidation;

namespace Participation.Application.Feature.RegisterNeed.Commands.CreateRegisterNeed
{
	public class CreateRegisterNeedCommandValidator : AbstractValidator<CreateRegisterNeedCommand>
	{
		public CreateRegisterNeedCommandValidator()
		{
			RuleFor(x => x.CenterName).GreaterThan(0).WithMessage("CenterName is required");
			RuleFor(x => x.ProvinceId).GreaterThan(0).WithMessage("ProvinceId is required");
			RuleFor(x => x.CityId).GreaterThan(0).WithMessage("CityId is required");
			RuleFor(x => x.MainCategoryId).GreaterThan(0).WithMessage("MainCategoryId is required");
		}
	}
}