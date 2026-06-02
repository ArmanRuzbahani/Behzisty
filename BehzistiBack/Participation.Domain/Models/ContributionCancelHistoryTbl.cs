using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ContributionCancelHistoryTbl")]
public partial class ContributionCancelHistoryTbl
{
    [Key]
    public int CancelHistoryID { get; set; }

    public int CancelRequestID { get; set; }

    public int UserID { get; set; }

    public byte ActionType { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("CancelRequestID")]
    [InverseProperty("ContributionCancelHistoryTbls")]
    public virtual ContributionCancelRequestTbl CancelRequest { get; set; } = null!;

    [ForeignKey("UserID")]
    [InverseProperty("ContributionCancelHistoryTbls")]
    public virtual UserTbl User { get; set; } = null!;
}
