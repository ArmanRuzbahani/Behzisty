using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("PaymentCancelRequestTbl")]
public partial class PaymentCancelRequestTbl
{
    [Key]
    public int PaymentCancleRequestID { get; set; }

    public int ContributionBaseID { get; set; }

    public int PaymentID { get; set; }

    public string Description { get; set; } = null!;

    public byte Status { get; set; }

    public int CurrentRoleID { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public string? RejectDescription { get; set; }

    [ForeignKey("ContributionBaseID")]
    [InverseProperty("PaymentCancelRequestTbls")]
    public virtual ContributionBaseTbl ContributionBase { get; set; } = null!;

    [ForeignKey("CurrentRoleID")]
    [InverseProperty("PaymentCancelRequestTbls")]
    public virtual UserRoleTbl CurrentRole { get; set; } = null!;

    [ForeignKey("PaymentID")]
    [InverseProperty("PaymentCancelRequestTbls")]
    public virtual PaymentAttemptTbl Payment { get; set; } = null!;
}
