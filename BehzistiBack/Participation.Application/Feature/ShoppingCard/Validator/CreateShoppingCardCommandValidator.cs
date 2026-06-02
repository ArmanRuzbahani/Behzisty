using FluentValidation;
using Participation.Application.Feature.ShoppingCard.Request.Commands.CreateShoppingCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ShoppingCard.Validator
{
    public class CreateShoppingCardCommandValidator : AbstractValidator<CreateShoppingCardCommand>
    {
        public CreateShoppingCardCommandValidator()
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
