using FluentValidation;
using Participation.Application.Feature.Campaign.Request.Commands.UploadCampaignMedia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Campaign.Validator
{
    public class UploadCampaignMediaCommandValidator : AbstractValidator<UploadCampaignMediaCommand>
    {
        public UploadCampaignMediaCommandValidator() 
        {
            RuleFor(x => x.PosterFiles)
                .NotNull()
                .WithMessage("بارگذاری پوستر الزامی است.");

        }

    }
}
