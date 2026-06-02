using FluentValidation;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.USSD.Request.Commands.CreateUSSD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.USSD.Validator
{
    public class CreateUSSDCommandValidator : AbstractValidator<CreateUSSDCommand>
    {
        public CreateUSSDCommandValidator()
        {
            RuleFor(x => x.ReciveDate)
                .NotEmpty().WithMessage("تاریخ دریافت الزامی است");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("تاریخ پایان الزامی است");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.ReciveDate)
                .WithMessage("تاریخ پایان باید بزرگتر از تاریخ دریافت باشد");

            RuleFor(x => x.DonorNationalCode)
                .NotEmpty()
                .WithMessage("کدملی نیکوکار الزامی می باشد.")
                .When(x => x.AnonymousDonor == false);


            When(x => x.AnonymousDonor == false, () =>
            {
                RuleFor(x => x.DonorNationalCode)
                    .NotNull()
                    .WithMessage("کدملی نمی تواند null باشد");

                RuleFor(x => x.DonorNationalCode)
                    .MinimumLength(10)
                    .WithMessage("کدملی باید حداقل 10 کاراکتر باشد")
                    .When(x => !string.IsNullOrEmpty(x.DonorNationalCode));
            });
        }
    }
}
