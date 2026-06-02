using AutoMapper;
using Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign;
using Participation.Application.Feature.Campaign.Request.Commands.DeleteCampaign;
//using Participation.Application.Feature.Campaign.Request.Commands.UpdateCampaign;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.DeleteCash;
using Participation.Application.Feature.CashCard.Request.Commands.CreateCashCard;
using Participation.Application.Feature.CashCard.Request.Commands.DeleteCashCard;
using Participation.Application.Feature.Check.Request.Command.CreateCheck;
using Participation.Application.Feature.Check.Request.Command.DeleteCheck;
using Participation.Application.Feature.Contribution.Request.Command.CreateContribution;
using Participation.Application.Feature.File.Request.Command.UploadFile;
using Participation.Application.Feature.NonCash.Request.Command.CreateNonCash;
using Participation.Application.Feature.NonCash.Request.Command.DeleteNonCash;
using Participation.Application.Feature.RegisterNeed.Commands.CreateRegisterNeed;
using Participation.Application.Feature.ShoppingCard.Request.Commands.CreateShoppingCard;
using Participation.Application.Feature.ShoppingCard.Request.Commands.DeleteShoppingCard;
using Participation.Application.Feature.USSD.Request.Commands.CreateUSSD;
using Participation.Application.Feature.USSD.Request.Commands.DeleteUSSD;
using Participation.Application.Responses;
using Participation.Domain.Entity;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateCampaignCommand, CampaignTbl>()
                .ForMember(dest => dest.CampaignID, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true))
                .ForMember(dest => dest.CampaignProvinceTbls, opt => opt.Ignore())
                .ForMember(dest => dest.FileTbls, opt => opt.Ignore())
                .ForMember(dest => dest.CampaignGoalTbls, opt => opt.Ignore())
                .ForMember(dest => dest.ParticipationProvinceOptionID, opt => opt.Ignore()) 
                .ForMember(dest => dest.ProvinceID,
                    opt => opt.MapFrom(src =>
                        src.Scope == CampaignScope.Provincial ? src.ProvinceId : (int?)null));


            CreateMap<CreateCampaignGoalDto, CampaignGoalTbl>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.CampaignId, opt => opt.Ignore())
                .ForMember(dest => dest.CampaignGoalId, opt => opt.Ignore());


            CreateMap<CampaignTbl, CampaignDto>()
                .ForMember(dest => dest.Goals,
                    opt => opt.MapFrom(src => src.CampaignGoalTbls))

                .ForMember(dest => dest.Files,
                    opt => opt.MapFrom(src => src.FileTbls))

                .ForMember(dest => dest.ParticipationProvinceOptionId,
                    opt => opt.MapFrom(src => src.CampaignProvinceTbls
                        .Select(x => x.ParticipationProvinceOptionID)
                        .ToList()));

            CreateMap<CampaignGoalTbl, CampaignGoalDto>().ReverseMap();

            CreateMap<DeleteCampaignCommand, CampaignTbl>().ReverseMap();


            CreateMap<ContributionBaseTbl, ContributionBaseDto>().ReverseMap();
            CreateMap<CreateContributionDto, ContributionBaseTbl>().ReverseMap();
            CreateMap<CreateContributionCommand, ContributionBaseTbl>().ReverseMap();

            CreateMap<FileTbl, FileDto>().ReverseMap();

            CreateMap<CashTypeTbl, CashTypeDto>().ReverseMap();

            CreateMap<CashTbl, CashDto>()
                    .ForMember(dest => dest.ContributionBase, opt => opt.MapFrom(src => src.ContributionBase))
                    .ReverseMap();
            CreateMap<CreateCashCommand, CashTbl>().ReverseMap();
            CreateMap<DeleteCashCommand, CashTbl>().ReverseMap();


            CreateMap<CampaignGoalItemTbl, CampaignGoalItemDto>().ReverseMap();

            CreateMap<ContributionPurposeTbl, ContributionPurposeDto>().ReverseMap();

            CreateMap<CashCardTbl, CashCardDto>()
                    .ForMember(dest => dest.ContributionBase, opt => opt.MapFrom(src => src.ContributionBase))
                    .ReverseMap();
            CreateMap<CreateCashCardCommand, CashCardTbl>().ReverseMap();
            CreateMap<DeleteCashCardCommand, CashCardTbl>().ReverseMap();


            CreateMap<ReceivedCheckTbl, CheckDto>()
                    .ForMember(dest => dest.ContributionBase, opt => opt.MapFrom(src => src.ContributionBase))
                    .ReverseMap();
            CreateMap<CreateCheckCommand, ReceivedCheckTbl>().ReverseMap();
            CreateMap<DeleteCheckCommand, ReceivedCheckTbl>().ReverseMap();
            CreateMap<BankTbl, BankDto>();


            CreateMap<ShoppingCardTbl, ShoppingCardDto>()
                    .ForMember(dest => dest.ContributionBase, opt => opt.MapFrom(src => src.ContributionBase))
                    .ReverseMap();
            CreateMap<CreateShoppingCardCommand, ShoppingCardTbl>().ReverseMap();
            CreateMap<DeleteShoppingCardCommand, ShoppingCardTbl>().ReverseMap();
            CreateMap<ShoppingDto, ShoppingTbl>().ReverseMap();

            CreateMap<NonCashTbl, NonCashDto>()
                    .ForMember(dest => dest.ContributionBase, opt => opt.MapFrom(src => src.ContributionBase))
                    .ReverseMap();
            CreateMap<CreateNonCashCommand, NonCashTbl>().ReverseMap();
            CreateMap<DeleteNonCashCommand, NonCashTbl>().ReverseMap();

            CreateMap<ContributionCancelRequestTbl, ContributionCancelRequestDto>();


            CreateMap<USSDTbl, USSDDto>()
                    .ForMember(dest => dest.ContributionBase, opt => opt.MapFrom(src => src.ContributionBase))
                    .ReverseMap();
            CreateMap<CreateUSSDCommand, USSDTbl>().ReverseMap();
            CreateMap<DeleteUSSDCommand, USSDTbl>().ReverseMap();
            CreateMap<CreateUSSDPaymentDto, USSDPaymentTbl>().ReverseMap();
            CreateMap<USSDPaymentDto, USSDPaymentTbl>().ReverseMap();
            CreateMap<USSDPaymentMethodDto, USSDPaymentMethodTbl>().ReverseMap();

			CreateMap<RegisterNeedTbl, RegisterNeedDto>();
			CreateMap<CreateRegisterNeedCommand, RegisterNeedTbl>();
		}
    }
}
