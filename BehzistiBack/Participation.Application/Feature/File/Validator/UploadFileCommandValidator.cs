using FluentValidation;
using Microsoft.AspNetCore.Http;
using Participation.Application.Feature.File.Request.Command.UploadFile;
using Participation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.File.Validator
{
    public class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
    {
       public UploadFileCommandValidator() 
       { 
            RuleFor(x => x.FileType)
                .IsInEnum().WithMessage("نوع فایل معتبر نیست");

            RuleFor(x => x.File).NotNull().WithMessage("فایل ارسال نشده است");

            RuleFor(x => x.File)
                 .Must((cmd, file) => file == null || IsValidContentType(file, cmd.FileType))
                 .WithMessage("فرمت فایل برای این نوع مجاز نیست");

            RuleFor(x => x.File)
                .Must((cmd, file) => file == null || IsValidSize(file.Length, cmd.FileType))
                .WithMessage("حجم فایل بیش از حد مجاز است");

            RuleFor(x => x.File)
               .Must((cmd, file) => file == null || IsValidExtension(file.FileName, cmd.FileType))
               .WithMessage("پسوند فایل برای این نوع مجاز نیست");

            RuleFor(x => x.File)
                .MustAsync(async (cmd, file, ct) => file == null || await IsValidContent(file, cmd.FileType, ct))
                .WithMessage("محتوای فایل معتبر نیست");

            RuleFor(x => x.CampaignID)
                .GreaterThan(0).WithMessage("شناسه کمپین معتبر نیست")
                .When(x => x.CampaignID.HasValue);

            RuleFor(x => x.CancelRejectID)
                .GreaterThan(0).WithMessage("شناسه رد درخواست معتبر نیست")
                .When(x => x.CancelRejectID.HasValue);

        }
        private bool IsValidContentType(IFormFile file, FileType fileType)
        {
            var allowedTypes = fileType switch
            {
                FileType.Poster => new[] { "image/jpeg", "image/png", "image/bmp", "image/tiff", "image/webp" },
                FileType.Motion => new[] { "video/mp4", "video/quicktime", "video/webm", "video/x-ms-wmv" },
                FileType.Document => new[] { "application/pdf", "application/msword",
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
                FileType.DocumentImage => new[] { "image/jpeg", "image/png", "image/bmp", "image/tiff" },
                FileType.Avatar => new[] { "image/jpeg", "image/png", "image/webp" },
                FileType.Image => new[] { "image/jpeg", "image/png", "image/bmp", "image/tiff", "image/webp", "image/gif" },
                _ => Array.Empty<string>()
            };

            return allowedTypes.Contains(file.ContentType?.ToLower() ?? "");
        }

        private bool IsValidSize(long size, FileType fileType)
        {
            var maxSize = fileType switch
            {
                FileType.Poster => 5 * 1024 * 1024,
                FileType.Motion => 100 * 1024 * 1024,
                FileType.Document => 10 * 1024 * 1024,
                FileType.DocumentImage => 5 * 1024 * 1024,
                FileType.Image => 10 * 1024 * 1024,
                FileType.Avatar => 2 * 1024 * 1024,
                _ => 10 * 1024 * 1024

            };
            return size <= maxSize;
                
        }
        private bool IsValidExtension(string fileName, FileType fileType)
        {
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            var extensions = fileType switch
            {
                FileType.Poster => new[] { ".jpg", ".jpeg", ".png", ".bmp", ".tiff", ".webp" },
                FileType.Motion => new[] { ".mp4", ".mov", ".webm", ".wmv" },
                FileType.Document => new[] { ".pdf", ".doc", ".docx" },
                FileType.DocumentImage => new[] { ".jpg", ".jpeg", ".png", ".bmp", ".tiff" },
                FileType.Avatar => new[] { ".jpg", ".jpeg", ".png", ".webp" },
                FileType.Image => new[] { ".jpg", ".jpeg", ".png", ".bmp", ".tiff", ".webp", ".gif" },
                _ => Array.Empty<string>()
            };
            return extensions.Contains(ext);
        }

        private async Task<bool> IsValidContent(IFormFile file, FileType fileType, CancellationToken ct)
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, ct);
            var data = memoryStream.ToArray();
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (ext == ".pdf")
                return data.Length >= 4 && data[0] == 0x25 && data[1] == 0x50 && data[2] == 0x44 && data[3] == 0x46;
            if (ext == ".jpg" || ext == ".jpeg")
                return data.Length > 3 && data[0] == 0xFF && data[1] == 0xD8 &&
                       data[data.Length - 2] == 0xFF && data[data.Length - 1] == 0xD9;
            if (ext == ".png")
                return data.Length > 4 && data[0] == 0x89 && data[1] == 0x50 &&
                       data[2] == 0x4E && data[3] == 0x47;
            return true;
        }
    }
}

