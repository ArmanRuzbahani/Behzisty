using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CampaignTbl")]
public partial class CampaignTbl
{
    [Key]
    public int CampaignID { get; set; }

    public int MeasurementId { get; set; }

    public int? ParticipationProvinceOptionID { get; set; }

    [StringLength(200)]
    public string Title { get; set; } = null!;

    public byte? Scope { get; set; }

    public int? ProvinceID { get; set; }

    public bool IsActive { get; set; }

    [Precision(3)]
    public DateTime StartAt { get; set; }

    [Precision(3)]
    public DateTime? EndAt { get; set; }

    public string? Description { get; set; }

    [Precision(3)]
    public DateTime CreatedAt { get; set; }

    [Precision(3)]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("Campaign")]
    public virtual ICollection<CampaignGoalTbl> CampaignGoalTbls { get; set; } = new List<CampaignGoalTbl>();

    [InverseProperty("Campaign")]
    public virtual ICollection<CampaignProvinceTbl> CampaignProvinceTbls { get; set; } = new List<CampaignProvinceTbl>();

    [InverseProperty("Campaign")]
    public virtual ICollection<ContributionBaseTbl> ContributionBaseTbls { get; set; } = new List<ContributionBaseTbl>();

    [InverseProperty("Campaign")]
    public virtual ICollection<FileTbl> FileTbls { get; set; } = new List<FileTbl>();

    [ForeignKey("ProvinceID")]
    [InverseProperty("CampaignTbls")]
    public virtual ProvinceTbl? Province { get; set; }
}
