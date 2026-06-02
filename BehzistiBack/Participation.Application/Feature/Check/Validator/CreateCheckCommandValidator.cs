using FluentValidation;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Check.Request.Command.CreateCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Check.Validator
{
    public class CreateCheckCommandValidator : AbstractValidator<CreateCheckCommand>
    {

        public CreateCheckCommandValidator()
        {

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
