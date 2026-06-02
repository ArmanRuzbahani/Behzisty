//using AutoMapper;
//using MediatR;
//using Microsoft.Extensions.Logging;
//using Participation.Application.Contracts;
//using Participation.Application.Feature.Campaign.Request.Commands.UpdateCampaign;
//using Participation.Application.Feature.Campaign.Validator;
//using Participation.Application.Responses;
//using Participation.Domain.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using MediatR;
//using Participation.Domain.Enums;

//namespace Participation.Application.Feature.Campaign.Handler.Commands.UpdateCampaign
//{
//    public class UpdateCampaignCommandHandler(ICampaignRepository _campaignrepository,IFileRepository _fileRepository, IMapper _mapper,
//        ILogger<UpdateCampaignCommandHandler> _logger) : IRequestHandler<UpdateCampaignCommand, BaseCommandResponse>
//    {
//        public async Task<BaseCommandResponse> Handle(UpdateCampaignCommand request, CancellationToken cancellationToken)
//        {
//            var response = new BaseCommandResponse();
//            var validator = new UpdateCampaignCommandValidator();
//            var validationResult = await validator.ValidateAsync(request);

//            if (!validationResult.IsValid)
//            {
//                response.Success = false;
//                response.Message = "Update Failed";
//                response.Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
//                return response;
//            }
//            var campaign = await _campaignrepository.GetCampaignById(request.CampaignId);

//            if (campaign == null)
//            {
//                response.Success = false;
//                response.Message = "کمپین یافت نشد.";
//                return response;
//            }

//            _mapper.Map(request, campaign);

//            //حذف پوستر
//            if (request.PosterFilesToDelete != null && request.PosterFilesToDelete.Any())
//            {
//                foreach (var fileId in request.PosterFilesToDelete)
//                {
//                    var file = await _fileRepository.GetFileById(fileId);
//                    if (file != null && file.CampaignID == request.CampaignId)
//                    {
//                        //حذف از دیسک
//                        await _fileRepository.DeletePhysicalFileAsync(file.FilePath);
//                        //حذف از دیتابیس
//                        await _fileRepository.DeleteFile(file);
//                        _logger.LogInformation($"File {fileId} deleted");
//                    }
//                }
//            }

//            //آپلود پوستر
//            if (request.PosterFiles != null && request.PosterFiles.Any())
//            {
//                foreach (var file in request.PosterFiles)
//                {
//                    var filePath = await _fileRepository.SavePhysicalFileAsync(file, FileType.Poster, cancellationToken);

//                    var fileEntity = new FileTbl
//                    {
//                        CampaignID = request.CampaignId,
//                        FileName = Path.GetFileName(filePath),
//                        OriginalFileName = file.FileName,
//                        FilePath = filePath,
//                        FileSize = file.Length,
//                        ContentType = file.ContentType,
//                        FileType = (byte)FileType.Poster,
//                        CreatedAt = DateTime.Now
//                    };
//                    await _fileRepository.InsertFile(fileEntity);
//                    _logger.LogInformation($"New poster file uploaded");


//                }
//            }


//            //حذف موشن 
//            if (request.MotionFilesToDelete != null && request.MotionFilesToDelete.Any())
//            {
//                foreach (var fileId in request.MotionFilesToDelete)
//                {
//                    var file = await _fileRepository.GetFileById(fileId);
//                    if (file != null && file.CampaignID == request.CampaignId)
//                    {
//                        //حذف از دیسک
//                        await _fileRepository.DeletePhysicalFileAsync(file.FilePath);
//                        //حذف از دیتابیس
//                        await _fileRepository.DeleteFile(file);
//                        _logger.LogInformation($"File {fileId} deleted");
//                    }
//                }
//            }   

//            // آپلود موشن
//            if (request.MotionFiles != null && request.MotionFiles.Any())
//            {
//                foreach (var file in request.MotionFiles)
//                {
//                        var filePath = await _fileRepository.SavePhysicalFileAsync(file, FileType.Motion, cancellationToken);
//                        var fileEntity = new FileTbl
//                        {
//                            CampaignID = request.CampaignId,
//                            FileName = Path.GetFileName(filePath),
//                            OriginalFileName = file.FileName,
//                            FilePath = filePath,
//                            FileSize = file.Length,
//                            ContentType = file.ContentType,
//                            FileType = (byte)FileType.Motion,
//                            CreatedAt = DateTime.Now
//                        };
//                        await _fileRepository.InsertFile(fileEntity);
//                        _logger.LogInformation($"New motion file uploaded");


//                }
//            }

//            await _campaignrepository.DeleteAllCampaignProvinces(campaign.CampaignID);

//            campaign.UpdatedAt = DateTime.Now;
//            var result = await _campaignrepository.UpdateCampaign(campaign);

//            if (result == null)
//            {
//                response.Success = false;
//                response.Message = "Update failed";
//                return response;
//            }


//            response.Success = true;
//            response.Id = result.CampaignID;
//            response.Message = "Update Successful";
                
//            _logger.LogInformation($"Campaign with Id {result.CampaignID} Updated");

//            return response;
//        }

//    }
//}


   

