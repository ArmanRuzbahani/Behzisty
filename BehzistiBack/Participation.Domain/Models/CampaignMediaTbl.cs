using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CampaignMediaTbl")]
[Index("CampaignID", "MediaType", Name = "UX_CampaignMedia_UniqueTypePerCampaign", IsUnique = true)]
public partial class CampaignMediaTbl
{
    [Key]
    public int CampaignMediaID { get; set; }

    public int CampaignID { get; set; }

    public byte MediaType { get; set; }

    [StringLength(400)]
    public string StorageKey { get; set; } = null!;

    [StringLength(255)]
    public string? OriginalFileName { get; set; }

    [StringLength(100)]
    public string? ContentType { get; set; }

    [StringLength(10)]
    public string FileExt { get; set; } = null!;

    public long? FileSizeBytes { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("CampaignID")]
    [InverseProperty("CampaignMediaTbls")]
    public virtual CampaignTbl Campaign { get; set; } = null!;
}
