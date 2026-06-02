using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.File.Request.Command.DeleteFile;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.File.Handler.Command
{
    public class DeleteFileCommandHandler(IFileRepository _fileRepository, 
                                         ILogger<DeleteFileCommandHandler> _logger) : IRequestHandler<DeleteFileCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();
            var file = await _fileRepository.GetFileById(request.FileID);

            if(file is null)
            {
                response.Success = false;
                response.Message = "Delete Failed";
                return response;
            }

            await _fileRepository.DeletePhysicalFileAsync(file.FilePath);


            await _fileRepository.DeleteFile(file);

            response.Id = request.FileID;
            response.Success = true;
            response.Message = "Delete Successful";

            return response;
           
        }
    }
}
