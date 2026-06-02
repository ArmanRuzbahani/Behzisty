using FluentValidation;
using Participation.Application.Feature.ContributionCancel.Request.Command.PaymentCancel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ContributionCancel.Validator
{
    public class CreatePaymentCancelRequestCommandValidator : AbstractValidator<CreatePaymentCancelRequestCommand>
    {
        public CreatePaymentCancelRequestCommandValidator()
        {
            RuleFor(x => x.ContributionBaseID)
                .GreaterThan(0);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(1000);
        }
    }
}
