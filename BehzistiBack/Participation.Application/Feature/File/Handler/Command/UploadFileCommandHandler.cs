using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Cash.Handler.Commands.CreateCash;
using Participation.Application.Feature.Cash.Request.Commands.CreateCash;
using Participation.Application.Feature.Cash.Validator;
using Participation.Application.Feature.File.Request.Command.UploadFile;
using Participation.Application.Feature.File.Validator;
using Participation.Application.Responses;
using Participation.Domain.Entity;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.File.Handler.Command
{
    public class UploadFileCommandHandler(IFileRepository _filerepository,
                               IMapper _mapper, ILogger<UploadFileCommandHandler> _logger) : IRequestHandler<UploadFileCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(UploadFileCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            //var validator = new UploadFileCommandValidator();
            //var validationResult = await validator.ValidateAsync(request);
            //if (!validationResult.IsValid)
            //{
            //    response.Success = false;
            //    response.Message = "Upload Failed";
            //    response.Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            //    return response;
            //}
            
             var filePath = await  _filerepository.SavePhysicalFileAsync(request.File, request.FileType, cancellationToken);
                
             if(string.IsNullOrEmpty(filePath))
             {
                 response.Success = false;
                 response.Message = "خطا در ذخیره فایل روی سرور";
                 return response;
             }

             var entity = new FileTbl
             {
                 FileName = Path.GetFileName(filePath),
                 OriginalFileName = request.File.FileName,
                 FilePath = filePath,
                 FileSize = request.File.Length,
                 ContentType = request.File.ContentType,
                 FileType = (byte)request.FileType,
                 CampaignID = request.CampaignID,
                 CancelRequestID = request.CancelRejectID,
                 CreatedAt = DateTime.Now
             };

             var result = await _filerepository.InsertFile(entity);
             response.Id = result.FileID;
             response.Success = true;
             response.Message = "Upload Successful";
             _logger.LogInformation($"File with Id {result.FileID} uploaded");
            
            return response;
        }
    
    }
}
