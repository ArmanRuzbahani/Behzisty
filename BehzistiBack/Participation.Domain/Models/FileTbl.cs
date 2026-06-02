using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("FileTbl")]
public partial class FileTbl
{
    [Key]
    public int FileID { get; set; }

    public int? CampaignID { get; set; }

    public int? ReceivedCheckID { get; set; }

    public int? CancelRequestID { get; set; }

    public byte FileType { get; set; }

    public string? FileName { get; set; }

    public string OriginalFileName { get; set; } = null!;

    public string? FilePath { get; set; }

    [StringLength(100)]
    public string? ContentType { get; set; }

    public long? FileSize { get; set; }

    [Precision(3)]
    public DateTime CreatedAt { get; set; }

    public int? ContributionBaseID { get; set; }

    [ForeignKey("CampaignID")]
    [InverseProperty("FileTbls")]
    public virtual CampaignTbl? Campaign { get; set; }

    [ForeignKey("CancelRequestID")]
    [InverseProperty("FileTbls")]
    public virtual ContributionCancelRequestTbl? CancelRequest { get; set; }

    [ForeignKey("ReceivedCheckID")]
    [InverseProperty("FileTbls")]
    public virtual ReceivedCheckTbl? ReceivedCheck { get; set; }
}
