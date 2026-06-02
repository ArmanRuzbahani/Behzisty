using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.File.Request.Command.DeleteFile
{
    public record DeleteFileCommand(int FileID) : IRequest<BaseCommandResponse>;
}
