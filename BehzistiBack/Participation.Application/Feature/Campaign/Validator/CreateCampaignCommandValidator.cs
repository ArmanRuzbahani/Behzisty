using FluentValidation;
using Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign;
using Participation.Application.Feature.File.Validator;
using Participation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Participation.Application.Feature.Campaign.Validator
{
    public class CreateCampaignCommandValidator : AbstractValidator<CreateCampaignCommand>
    {
        public CreateCampaignCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("عنوان پویش الزامی است")
                .MaximumLength(200).WithMessage("عنوان پویش نباید بیشتر از ۲۰۰ کاراکتر باشد");

            RuleFor(x => x.MeasurementId)
                .NotEmpty().WithMessage("اساس سنجش الزامی است");

            RuleFor(x => x.StartAt) 
                .NotEmpty().WithMessage("تاریخ شروع الزامی است");

            RuleFor(x => x.EndAt)
                .GreaterThan(x => x.StartAt)
                .WithMessage("تاریخ پایان باید بزرگتر از تاریخ شروع باشد")
                .When(x => x.EndAt.HasValue);

            RuleFor(x => x.ProvinceId)
                .NotEmpty().WithMessage("برای پویش استانی، انتخاب استان الزامی است")
                .When(x => x.Scope == CampaignScope.Provincial);


            RuleFor(x => x.ParticipationProvinceOptionId)
                .Must(provinces =>
                {
                    if (provinces == null)
                        return false;

                    if (provinces.Contains(1))
                        return true;

                    return provinces.Count >= 2;
                })
                .WithMessage("برای پویش ملی، انتخاب حداقل دو استان الزامی است")
                .When(x => x.Scope == CampaignScope.National);


            RuleFor(x => x.Goals)
                .NotEmpty()
                .WithMessage("حداقل یک هدف باید تعریف شود");

            
            RuleForEach(x => x.Goals)
                .ChildRules(goal =>
                {
                    goal.RuleFor(g => g.CampaignGoalTypeId)
                        .NotEmpty().WithMessage("نوع هدف الزامی است");

                    goal.When(g => g.CampaignGoalTypeId == 1, () => 
                    {
                        goal.RuleFor(g => g.Title)
                            .MaximumLength(200); 
                    });

                    goal.When(g => g.CampaignGoalTypeId == 2, () => 
                    {
                        goal.RuleFor(g => g.CampaignGoalItemId)
                            .NotEmpty().WithMessage("انتخاب اقلام هدف الزامی است");

                        goal.RuleFor(g => g.RequiredCount)
                            .NotEmpty().WithMessage("تعداد مورد نیاز الزامی است")
                            .GreaterThan(0).WithMessage("تعداد باید بیشتر از 0 باشد");
                    });

                    goal.When(g => g.CampaignGoalTypeId == 3, () => 
                    {
                        goal.RuleFor(g => g.RequiredAmount)
                            .NotEmpty().WithMessage("مبلغ مورد نیاز الزامی است")
                            .GreaterThan(0).WithMessage("مبلغ باید بیشتر از 0 باشد");
                    });
                });
        }
    }
}
    