using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CampaignGoalItemTbl")]
public partial class CampaignGoalItemTbl
{
    [Key]
    public int CampaignGoalItemId { get; set; }

    [StringLength(500)]
    public string Title { get; set; } = null!;

    public bool IsActive { get; set; }

    [InverseProperty("CampaignGoalItem")]
    public virtual ICollection<CampaignGoalTbl> CampaignGoalTbls { get; set; } = new List<CampaignGoalTbl>();
}
