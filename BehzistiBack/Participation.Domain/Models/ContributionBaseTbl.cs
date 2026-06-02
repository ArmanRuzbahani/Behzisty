using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ContributionBaseTbl")]
public partial class ContributionBaseTbl
{
    [Key]
    public int ContributionBaseID { get; set; }

    public int UserID { get; set; }

    public int? ContributionInputID { get; set; }

    public int CashTypeID { get; set; }

    public int? CampaignId { get; set; }

    public int? CampaignGoalId { get; set; }

    public int? ParticipationProvinceOptionID { get; set; }

    public int Amount { get; set; }

    [Precision(3)]
    public DateTime ReciveDate { get; set; }

    public int? ContributionPurposeID { get; set; }

    [Precision(3)]
    public DateTime? CreditedDate { get; set; }

    [StringLength(50)]
    public string? ReceiptNumber { get; set; }

    public int? ProvinceID { get; set; }

    public int? CityID { get; set; }

    public int? CenterID { get; set; }

    public byte Status { get; set; }

    [StringLength(50)]
    public string? FinalReceiptNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? PaidAt { get; set; }

    [ForeignKey("CampaignId")]
    [InverseProperty("ContributionBaseTbls")]
    public virtual CampaignTbl? Campaign { get; set; }

    [InverseProperty("ContributionBase")]
    public virtual ICollection<CashCardTbl> CashCardTbls { get; set; } = new List<CashCardTbl>();

    [InverseProperty("ContributionBase")]
    public virtual CashTbl? CashTbl { get; set; }

    [ForeignKey("CashTypeID")]
    [InverseProperty("ContributionBaseTbls")]
    public virtual CashTypeTbl CashType { get; set; } = null!;

    [InverseProperty("ContributionBase")]
    public virtual ICollection<ContributionCancelRequestTbl> ContributionCancelRequestTbls { get; set; } = new List<ContributionCancelRequestTbl>();

    [ForeignKey("ContributionPurposeID")]
    [InverseProperty("ContributionBaseTbls")]
    public virtual ContributionPurposeTbl? ContributionPurpose { get; set; }

    [InverseProperty("ContributionBase")]
    public virtual ICollection<NonCashTbl> NonCashTbls { get; set; } = new List<NonCashTbl>();

    [ForeignKey("ParticipationProvinceOptionID")]
    [InverseProperty("ContributionBaseTbls")]
    public virtual ParticipationProvinceOptionTbl? ParticipationProvinceOption { get; set; }

    [InverseProperty("ContributionBase")]
    public virtual ICollection<PaymentAttemptTbl> PaymentAttemptTbls { get; set; } = new List<PaymentAttemptTbl>();

    [InverseProperty("ContributionBase")]
    public virtual ICollection<PaymentCancelRequestTbl> PaymentCancelRequestTbls { get; set; } = new List<PaymentCancelRequestTbl>();

    [ForeignKey("ProvinceID")]
    [InverseProperty("ContributionBaseTbls")]
    public virtual ProvinceTbl? Province { get; set; }

    [InverseProperty("ContributionBase")]
    public virtual ICollection<ReceivedCheckTbl> ReceivedCheckTbls { get; set; } = new List<ReceivedCheckTbl>();

    [InverseProperty("ContributionBase")]
    public virtual ICollection<ShoppingCardTbl> ShoppingCardTbls { get; set; } = new List<ShoppingCardTbl>();

    [InverseProperty("ContributionBase")]
    public virtual ICollection<USSDTbl> USSDTbls { get; set; } = new List<USSDTbl>();

    [ForeignKey("UserID")]
    [InverseProperty("ContributionBaseTbls")]
    public virtual UserTbl User { get; set; } = null!;
}
