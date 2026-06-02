using FluentValidation;
using Participation.Application.Feature.Campaign.Request.Commands.UploadCampaignMedia;
using Participation.Application.Feature.Check.Request.UploadCheckMedia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Check.Validator
{
    public class UploadCheckMediaCommandValidator : AbstractValidator<UploadCheckMediaCommand>
    {
        public UploadCheckMediaCommandValidator()
        {
            RuleFor(x => x.CheckImage)
                .NotNull()
                .WithMessage("بارگذاری تصویر چک الزامی است.");

        }
    }
}
