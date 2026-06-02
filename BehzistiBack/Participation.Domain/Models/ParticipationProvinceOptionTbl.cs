using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ParticipationProvinceOptionTbl")]
public partial class ParticipationProvinceOptionTbl
{
    [Key]
    public int ParticipationProvinceOptionID { get; set; }

    public int? ProvinceID { get; set; }

    public bool IsHeadquarters { get; set; }

    [StringLength(100)]
    public string DisplayTitle { get; set; } = null!;

    public bool IsActive { get; set; }

    [InverseProperty("ParticipationProvinceOption")]
    public virtual ICollection<CampaignProvinceTbl> CampaignProvinceTbls { get; set; } = new List<CampaignProvinceTbl>();

    [InverseProperty("ParticipationProvinceOption")]
    public virtual ICollection<ContributionBaseTbl> ContributionBaseTbls { get; set; } = new List<ContributionBaseTbl>();

    [InverseProperty("ParticipationProvinceOption")]
    public virtual ICollection<PaymentGatewayAccountTbl> PaymentGatewayAccountTbls { get; set; } = new List<PaymentGatewayAccountTbl>();

    [ForeignKey("ProvinceID")]
    [InverseProperty("ParticipationProvinceOptionTbl")]
    public virtual ProvinceTbl? Province { get; set; }
}
