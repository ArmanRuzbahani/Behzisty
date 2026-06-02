using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CampaignGoalTbl")]
public partial class CampaignGoalTbl
{
    [Key]
    public int CampaignGoalId { get; set; }

    public int CampaignId { get; set; }

    [StringLength(500)]
    public string? Title { get; set; }

    public int CampaignGoalTypeId { get; set; }

    public int? CampaignGoalItemId { get; set; }

    public int? RequiredCount { get; set; }

    public long? RequiredAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey("CampaignId")]
    [InverseProperty("CampaignGoalTbls")]
    public virtual CampaignTbl Campaign { get; set; } = null!;

    [ForeignKey("CampaignGoalItemId")]
    [InverseProperty("CampaignGoalTbls")]
    public virtual CampaignGoalItemTbl? CampaignGoalItem { get; set; }

    [ForeignKey("CampaignGoalTypeId")]
    [InverseProperty("CampaignGoalTbls")]
    public virtual CampaignGoalTypeTbl CampaignGoalType { get; set; } = null!;
}
