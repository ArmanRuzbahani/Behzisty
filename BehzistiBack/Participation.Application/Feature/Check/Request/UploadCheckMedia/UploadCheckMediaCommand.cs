using MediatR;
using Microsoft.AspNetCore.Http;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Check.Request.UploadCheckMedia
{

    public sealed record UploadCheckMediaCommand(
    int RecivecCheckId,
    List<IFormFile> CheckImage
    ) : IRequest<BaseCommandResponse>;
}
