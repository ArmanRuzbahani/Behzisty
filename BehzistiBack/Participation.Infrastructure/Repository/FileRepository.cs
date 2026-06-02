using Microsoft.AspNetCore.Http;
using Participation.Application.Contracts;
using Participation.Domain.DbContext;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Participation.Infrastructure.Repository
{
    public class FileRepository : GenericRepository<FileTbl>, IFileRepository
    {
        private readonly ParticipationDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ILogger logger;


        public FileRepository(ParticipationDbContext context, IWebHostEnvironment hostingEnvironment) : base(context)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task<FileTbl?> GetFileById(int fileId)
        {
            return await _context.FileTbls.FindAsync(fileId);
        }

        public async Task<FileTbl> InsertFile(FileTbl file)
        {
            try
            {
                await _context.FileTbls.AddAsync(file);
                await _context.SaveChangesAsync();
                return file;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in InserFile: {ex.Message}");
                return null;
            }
            
        }
        public async Task<bool> DeleteFile(FileTbl file)
        {
            try
            {
                var data = _context.FileTbls.Find(file.FileID);
                _context.Remove(data);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }

        public async Task<string> SavePhysicalFileAsync(IFormFile file, FileType fileType, CancellationToken cancellationToken)
        {
            var folderName = GetFolderName(fileType);
            var uniqueFileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            var uploadPath = Path.Combine(_hostingEnvironment.ContentRootPath, "UserUploads", folderName);

            Directory.CreateDirectory(uploadPath);
            var fullPath = Path.Combine(uploadPath, uniqueFileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream, cancellationToken);

            return Path.Combine("UserUploads", folderName, uniqueFileName);
        }

        public async Task<bool> DeletePhysicalFileAsync(string filePath)
        {
            try
            {
                var fullPath = Path.Combine(_hostingEnvironment.ContentRootPath, filePath);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }


        private string GetFolderName(FileType fileType) => fileType switch
        {
            FileType.Poster => "Posters",
            FileType.Motion => "Motions",
            FileType.Document => "Documents",
            FileType.DocumentImage => "DocumentImages",
            FileType.Avatar => "Avatars",
            FileType.Image => "Images",
            _ => "Others"
        };
    }
}

