using MediatR;
using Microsoft.AspNetCore.Http;
using Participation.Application.Responses;
using Participation.Domain.Entity;
using Participation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.File.Request.Command.UploadFile
{
    public record UploadFileCommand
    (
        int? CampaignID,
        int? CancelRejectID,
        FileType FileType,
        IFormFile File
    ) : IRequest<BaseCommandResponse>;

}
