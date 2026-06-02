using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CampaignGoalTypeTbl")]
public partial class CampaignGoalTypeTbl
{
    [Key]
    public int CampaignGoalTypeId { get; set; }

    [StringLength(200)]
    public string Title { get; set; } = null!;

    public bool IsActive { get; set; }

    [InverseProperty("CampaignGoalType")]
    public virtual ICollection<CampaignGoalTbl> CampaignGoalTbls { get; set; } = new List<CampaignGoalTbl>();
}
