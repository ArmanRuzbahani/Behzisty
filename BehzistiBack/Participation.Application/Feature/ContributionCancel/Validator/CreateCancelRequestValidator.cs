using FluentValidation;
using Participation.Application.Feature.ContributionCancel.Request.Command.ContributionsCancel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ContributionCancel.Validator
{
    public class CreateCancelRequestValidator : AbstractValidator<CreateCancelRequestCommand>
    {
        public CreateCancelRequestValidator()
        {
            RuleFor(x => x.ContributionBaseID)
                .GreaterThan(0)
                .WithMessage("شناسه مشارکت نامعتبر است.");
        }
    }
}
