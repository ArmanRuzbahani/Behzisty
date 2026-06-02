using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("PaymentGatewayAccountTbl")]
public partial class PaymentGatewayAccountTbl
{
    [Key]
    public int PaymentGatewayAccountID { get; set; }

    public int ParticipationProvinceOptionID { get; set; }

    public int PaymentGatewayProviderID { get; set; }

    public string? GatewayConfigJson { get; set; }

    public string? CallbackUrl { get; set; }

    public bool IsActive { get; set; }

    [ForeignKey("ParticipationProvinceOptionID")]
    [InverseProperty("PaymentGatewayAccountTbls")]
    public virtual ParticipationProvinceOptionTbl ParticipationProvinceOption { get; set; } = null!;

    [InverseProperty("PaymentGatewayAccount")]
    public virtual ICollection<PaymentAttemptTbl> PaymentAttemptTbls { get; set; } = new List<PaymentAttemptTbl>();

    [ForeignKey("PaymentGatewayProviderID")]
    [InverseProperty("PaymentGatewayAccountTbls")]
    public virtual PaymentGatewayProviderTbl PaymentGatewayProvider { get; set; } = null!;
}
