//using FluentValidation;
//using Participation.Application.Feature.Campaign.Request.Commands.UpdateCampaign;
//using Participation.Domain.Enums;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Participation.Application.Feature.Campaign.Validator
//{
//    public class UpdateCampaignCommandValidator : AbstractValidator<UpdateCampaignCommand>
//    {
//        public UpdateCampaignCommandValidator()
//        {

//            RuleFor(x => x.CampaignId)
//                .NotEmpty().WithMessage("شناسه پویش الزامی است");

//            RuleFor(x => x.Title)
//                .NotEmpty().WithMessage("عنوان پویش الزامی است")
//                .MaximumLength(200).WithMessage("عنوان پویش نباید بیشتر از ۲۰۰ کاراکتر باشد")
//                .When(x => x.Title != null);

//            RuleFor(x => x.MeasurementId)
//                .NotEmpty().WithMessage("اساس سنجش معتبر نیست")
//                .When(x => x.MeasurementId.HasValue && x.MeasurementId != 0);


//            RuleFor(x => x.StartAt)
//                .NotEmpty().WithMessage("تاریخ شروع الزامی است")
//                .When(x => x.StartAt.HasValue);

//            When(x => x.Scope.HasValue, () =>
//            {
//                RuleFor(x => x.ProvinceId)
//                    .NotEmpty().WithMessage("برای پویش استانی، انتخاب استان الزامی است")
//                    .When(x => x.Scope == CampaignScope.Provincial && x.ProvinceId.HasValue);

//                RuleFor(x => x.ProvinceIds)
//                    .Must(x => x != null && x.Count >= 2).WithMessage("برای پویش ملی، انتخاب حداقل دو استان الزامی است")
//                    .When(x => x.Scope == CampaignScope.National);
//            });
//        }
//    }
//}

