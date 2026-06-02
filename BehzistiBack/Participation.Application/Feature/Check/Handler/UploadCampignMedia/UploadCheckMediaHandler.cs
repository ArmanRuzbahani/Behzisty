using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Campaign.Handler.Commands.UploadCampaignMedia;
using Participation.Application.Feature.Campaign.Request.Commands.UploadCampaignMedia;
using Participation.Application.Feature.Check.Request.UploadCheckMedia;
using Participation.Application.Responses;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Check.Handler.UploadCampignMedia
{
    public class UploadCheckMediaHandler(IFileRepository _fileRepository,
                                  IMapper _mapper, ILogger<UploadCheckMediaHandler> _logger) : IRequestHandler<UploadCheckMediaCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(UploadCheckMediaCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();

            if ((request.CheckImage == null || !request.CheckImage.Any()))
            {
                response.Success = false;
                response.Message = "هیچ فایلی ارسال نشده";
                return response;
            }

            if (request.CheckImage != null && request.CheckImage.Any())
            {
                foreach (var file in request.CheckImage)
                {
                    var filePath = await _fileRepository.SavePhysicalFileAsync(file, FileType.Poster, cancellationToken);

                    var fileEntity = new FileTbl
                    {
                        ReceivedCheckID = request.RecivecCheckId,
                        FileName = Path.GetFileName(filePath),
                        OriginalFileName = file.FileName,
                        FilePath = filePath,
                        FileSize = file.Length,
                        ContentType = file.ContentType,
                        FileType = (byte)FileType.Image,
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
