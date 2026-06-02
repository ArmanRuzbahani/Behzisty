using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ProvinceTbl")]
public partial class ProvinceTbl
{
    [Key]
    public int ProvinceID { get; set; }

    [StringLength(250)]
    public string? ProvinceName { get; set; }

    [InverseProperty("Province")]
    public virtual ICollection<CampaignTbl> CampaignTbls { get; set; } = new List<CampaignTbl>();

    [InverseProperty("Province")]
    public virtual ICollection<ContributionBaseTbl> ContributionBaseTbls { get; set; } = new List<ContributionBaseTbl>();

    [InverseProperty("Province")]
    public virtual ParticipationProvinceOptionTbl? ParticipationProvinceOptionTbl { get; set; }
}
