using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("PaymentAttemptTbl")]
[Index("Authority", Name = "UX_PaymentAttemptTbl_Authority", IsUnique = true)]
public partial class PaymentAttemptTbl
{
    [Key]
    public int PaymentID { get; set; }

    public int ContributionBaseID { get; set; }

    public int PaymentGatewayAccountID { get; set; }

    [StringLength(100)]
    public string Authority { get; set; } = null!;

    public byte Status { get; set; }

    public DateTime RequestedAt { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public bool AnonymousDonor { get; set; }

    [StringLength(10)]
    public string? DonorNationalCode { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey("ContributionBaseID")]
    [InverseProperty("PaymentAttemptTbls")]
    public virtual ContributionBaseTbl ContributionBase { get; set; } = null!;

    [InverseProperty("Payment")]
    public virtual ICollection<PaymentCancelRequestTbl> PaymentCancelRequestTbls { get; set; } = new List<PaymentCancelRequestTbl>();

    [ForeignKey("PaymentGatewayAccountID")]
    [InverseProperty("PaymentAttemptTbls")]
    public virtual PaymentGatewayAccountTbl PaymentGatewayAccount { get; set; } = null!;
}
