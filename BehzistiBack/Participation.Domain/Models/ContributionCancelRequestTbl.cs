using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ContributionCancelRequestTbl")]
public partial class ContributionCancelRequestTbl
{
    [Key]
    public int CancelRequestID { get; set; }

    public int ContributionBaseID { get; set; }

    public int UserID { get; set; }

    public int? CurrentRoleID { get; set; }

    public byte? Status { get; set; }

    public string? RequestDescription { get; set; }

    public int? CancelReasonID { get; set; }

    public string? RejectDescription { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? FinalizedAt { get; set; }

    [ForeignKey("CancelReasonID")]
    [InverseProperty("ContributionCancelRequestTbls")]
    public virtual CancelReasonTbl? CancelReason { get; set; }

    [ForeignKey("ContributionBaseID")]
    [InverseProperty("ContributionCancelRequestTbls")]
    public virtual ContributionBaseTbl ContributionBase { get; set; } = null!;

    [InverseProperty("CancelRequest")]
    public virtual ICollection<ContributionCancelHistoryTbl> ContributionCancelHistoryTbls { get; set; } = new List<ContributionCancelHistoryTbl>();

    [ForeignKey("CurrentRoleID")]
    [InverseProperty("ContributionCancelRequestTbls")]
    public virtual UserRoleTbl? CurrentRole { get; set; }

    [InverseProperty("CancelRequest")]
    public virtual ICollection<FileTbl> FileTbls { get; set; } = new List<FileTbl>();

    [ForeignKey("UserID")]
    [InverseProperty("ContributionCancelRequestTbls")]
    public virtual UserTbl User { get; set; } = null!;
}
