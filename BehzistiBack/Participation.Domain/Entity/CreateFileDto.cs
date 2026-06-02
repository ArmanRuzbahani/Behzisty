using Participation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Entity
{
    public class CreateFileDto
    {
        public int? CampaignID { get; set; }
        public int? RejectID { get; set; }
        public FileType FileType { get; set; }  
        public byte[] StorageKey { get; set; } = null!;  
        public string FileName { get; set; } = null!; 
        public string ContentType { get; set; } = null!;  
        public long FileSizeBytes { get; set; }  
    }
}
