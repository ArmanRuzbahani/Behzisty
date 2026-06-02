using Participation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class FileDto
    {
        public int FileID { get; set; }
        public int? CampaignID { get; set; }
        public int? CancelRequestID { get; set; }
        public byte FileType { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? OriginalFileName { get; set; }
        public string? ContentType { get; set; }
        public long? FileSize { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? ContributionBaseID { get; set; }
    }
}
