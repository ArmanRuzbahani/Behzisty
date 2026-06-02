using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CampaignProvinceTbl")]
public partial class CampaignProvinceTbl
{
    [Key]
    public int CampaignProvinceID { get; set; }

    public int CampaignID { get; set; }

    public int? ParticipationProvinceOptionID { get; set; }

    [ForeignKey("CampaignID")]
    [InverseProperty("CampaignProvinceTbls")]
    public virtual CampaignTbl Campaign { get; set; } = null!;

    [ForeignKey("ParticipationProvinceOptionID")]
    [InverseProperty("CampaignProvinceTbls")]
    public virtual ParticipationProvinceOptionTbl? ParticipationProvinceOption { get; set; }
}
