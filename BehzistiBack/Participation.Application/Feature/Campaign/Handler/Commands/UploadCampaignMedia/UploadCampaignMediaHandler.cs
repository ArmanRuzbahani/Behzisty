using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Handler.Commands.CreateCampaign;
using Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign;
using Participation.Application.Feature.Campaign.Request.Commands.UploadCampaignMedia;
using Participation.Application.Responses;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Campaign.Handler.Commands.UploadCampaignMedia
{
    public class UploadCampaignMediaHandler(IFileRepository _fileRepository,
                                  IMapper _mapper, ILogger<UploadCampaignMediaHandler> _logger) : IRequestHandler<UploadCampaignMediaCommand, BaseCommandResponse>
    {

        public async Task<BaseCommandResponse> Handle(UploadCampaignMediaCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();

            if ((request.PosterFiles == null || !request.PosterFiles.Any()) &&
            (request.MotionFiles == null || !request.MotionFiles.Any()))
            {
                response.Success = false;
                response.Message = "هیچ فایلی ارسال نشده";
                return response;
            }

            //آپلود پوستر
            if (request.PosterFiles != null && request.PosterFiles.Any())
            {
                foreach (var file in request.PosterFiles)
                {
                    //ذخیره روی دیسک
                    var filePath = await _fileRepository.SavePhysicalFileAsync(file, FileType.Poster, cancellationToken);

                    //ذخیره در دیتابیس
                    var fileEntity = new FileTbl
                    {
                        CampaignID = request.CampaignId,
                        FileName = Path.GetFileName(filePath),
                        OriginalFileName = file.FileName,
                        FilePath = filePath,
                        FileSize = file.Length,
                        ContentType = file.ContentType,
                        FileType = (byte)FileType.Poster,
                        CreatedAt = DateTime.Now
                    };
                    await _fileRepository.InsertFile(fileEntity);

                }
            }

            // آپلود موشن
            if (request.MotionFiles != null && request.MotionFiles.Any())
            {
                foreach (var file in request.MotionFiles)
                {
                    var filePath = await _fileRepository.SavePhysicalFileAsync(file, FileType.Motion, cancellationToken);

                    var fileEntity = new FileTbl
                    {
                        CampaignID = request.CampaignId,
                        FileName = Path.GetFileName(filePath),
                        OriginalFileName = file.FileName,
                        FilePath = filePath,
                        FileSize = file.Length,
                        ContentType = file.ContentType,
                        FileType = (byte)FileType.Motion,
                        CreatedAt = DateTime.Now
                    };
                    await _fileRepository.InsertFile(fileEntity);
                }
            }

            response.Success = true;
            response.Message = "Files uploaded";
            return response;
        }
    }
}
