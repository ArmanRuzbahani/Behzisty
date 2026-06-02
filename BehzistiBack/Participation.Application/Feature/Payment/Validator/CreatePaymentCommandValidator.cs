using FluentValidation;
using Participation.Application.Feature.Payment.Request.Command.CreatePayment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Payment.Validator
{
    public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
    {
        public CreatePaymentCommandValidator()
        {
            RuleFor(x => x.Amount)
                .NotNull()
                .GreaterThan(0);

            RuleFor(x => x.CashTypeId)
                .NotNull();

            RuleFor(x => x.ReciveDate)
                .NotNull();

            RuleFor(x => x.ParticipationProvinceOptionID)
                .NotNull()
                .GreaterThan(0);

            RuleFor(x => x.CallbackUrl)
                .NotEmpty();
        }
    }
}
