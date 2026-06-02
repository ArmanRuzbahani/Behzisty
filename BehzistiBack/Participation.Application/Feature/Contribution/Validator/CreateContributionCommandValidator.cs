using FluentValidation;
using Participation.Application.Feature.Contribution.Request.Command.CreateContribution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Contribution.Validator
{
    public class CreateContributionCommandValidator : AbstractValidator<CreateContributionCommand>
    {
        public CreateContributionCommandValidator()
        {
            RuleFor(x => x.CashTypeId)
                  .NotNull()
                 .WithMessage("انتخاب نوع مشارکت الزامی است")

                 .GreaterThan(0)
                 .WithMessage("نوع مشارکت نامعتبر باشد");


            RuleFor(x => x.Amount)
                 .NotNull()
                 .WithMessage("مبلغ الزامی است")

                 .GreaterThan(0)
                 .WithMessage("مبلغ باید بیشتر از صفر باشد");

            RuleFor(x => x.ReciveDate)
                .NotNull().WithMessage("تاریخ دریافت الزامی است");


            RuleFor(x => x.CreditedDate)
                .GreaterThan(x => x.ReciveDate)
                .WithMessage("تاریخ واریز به حساب باید بزرگتر از تاریخ دریافت باشد")
                .When(x => x.CreditedDate.HasValue);

            When(x => x.CampaignId.HasValue, () =>
            {
                RuleFor(x => x.CampaignGoalId)
                    .NotNull()
                    .WithMessage("انتخاب هدف پویش الزامی است.")

                    .GreaterThan(0)
                    .WithMessage("هدف پویش نامعتبر است.");
            });

            When(x => !x.CampaignId.HasValue, () =>
            {
                RuleFor(x => x.ContributionPurposeId)
                    .NotNull()
                    .WithMessage("انتخاب نیت مشارکت الزامی است.")

                    .GreaterThan(0)
                    .WithMessage("نیت مشارکت نامعتبر است.");
            });
        }
    }
}
