using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("PaymentGatewayProviderTbl")]
public partial class PaymentGatewayProviderTbl
{
    [Key]
    public int PaymentGatewayProviderID { get; set; }

    [StringLength(500)]
    public string? ProviderName { get; set; }

    [StringLength(500)]
    public string? PaymentUrl { get; set; }

    [StringLength(500)]
    public string? VerifyUrl { get; set; }

    [StringLength(500)]
    public string? ReverseUrl { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("PaymentGatewayProvider")]
    public virtual ICollection<PaymentGatewayAccountTbl> PaymentGatewayAccountTbls { get; set; } = new List<PaymentGatewayAccountTbl>();
}
