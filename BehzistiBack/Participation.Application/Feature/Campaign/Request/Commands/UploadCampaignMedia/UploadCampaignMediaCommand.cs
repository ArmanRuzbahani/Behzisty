using MediatR;
using Microsoft.AspNetCore.Http;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Campaign.Request.Commands.UploadCampaignMedia
{
    public sealed record UploadCampaignMediaCommand(
    int CampaignId,
    List<IFormFile>? PosterFiles,
    List<IFormFile>? MotionFiles
    ) : IRequest<BaseCommandResponse>;
}
