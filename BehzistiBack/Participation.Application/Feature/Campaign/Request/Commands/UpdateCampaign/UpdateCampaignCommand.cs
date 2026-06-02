//using Participation.Application.Responses;
//using Participation.Domain.Enums;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using MediatR;
//using Microsoft.AspNetCore.Http;

//namespace Participation.Application.Feature.Campaign.Request.Commands.UpdateCampaign
//{
//     public sealed record UpdateCampaignCommand
//     (
//        int CampaignId,
//        string? Title,
//        CampaignScope? Scope,
//        int? ProvinceId,
//        List<int>? ProvinceIds,
//        int? MeasurementId,
//        DateTime? StartAt,
//        DateTime? EndAt,
//        string? Description,

//        List<IFormFile>? PosterFiles,      
//        List<IFormFile>? MotionFiles,      
//        List<int>? PosterFilesToDelete,    // پوسترهایی که باید حذف شوند
//        List<int>? MotionFilesToDelete,     // موشن‌هایی که باید حذف شوند

//        List<UpdateCampaignGoalDto>? Goals
//     ) : IRequest<BaseCommandResponse>;

//    public record UpdateCampaignGoalDto
//    (
//        int? CampaignGoalTypeId,
//        string? Title,
//        int? CampaignGoalItemId,
//        int? RequiredCount,
//        long? RequiredAmount
//    );
    
//}
