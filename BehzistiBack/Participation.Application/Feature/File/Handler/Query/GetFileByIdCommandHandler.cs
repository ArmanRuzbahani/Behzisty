using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata;
using Participation.Application.Contracts;
using Participation.Application.Feature.File.Request.Query;
using Participation.Application.Responses;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.File.Handler.Query
{
    public class GetFileByIdCommandHandler : IRequestHandler<GetFileByIdQuery, FileDto>
    {
        private readonly IMapper _mapper;
        private readonly IFileRepository _fileRepository;

        public GetFileByIdCommandHandler(IMapper mapper, IFileRepository fileRepository)
        {
            _mapper = mapper;
            _fileRepository = fileRepository;
        }
        public async Task<FileDto> Handle(GetFileByIdQuery request, CancellationToken cancellationToken)
        {
            var file = await _fileRepository.GetFileById(request.FileID);
            return _mapper.Map<FileDto>(file);
        }
    }
}
