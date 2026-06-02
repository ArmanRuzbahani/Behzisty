using Microsoft.AspNetCore.Http;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IFileRepository
    {
        Task<FileTbl> InsertFile(FileTbl file);
        Task<FileTbl?> GetFileById(int fileId);
        Task<bool> DeleteFile(FileTbl file);
        Task<string> SavePhysicalFileAsync(IFormFile file, FileType fileType,CancellationToken cancellationToken);
        Task<bool> DeletePhysicalFileAsync(string fileName);

    }
}
