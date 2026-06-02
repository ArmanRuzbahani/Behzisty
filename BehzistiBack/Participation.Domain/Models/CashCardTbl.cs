using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CashCardTbl")]
public partial class CashCardTbl
{
    [Key]
    public int CashCardID { get; set; }

    public int ContributionBaseID { get; set; }

    public int? SumAmount { get; set; }

    public int? BankID { get; set; }

    public DateTime ExpireDate { get; set; }

    public int CountCard { get; set; }

    public bool AnonymousDonor { get; set; }

    [StringLength(10)]
    public string? DonorNationalCode { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey("BankID")]
    [InverseProperty("CashCardTbls")]
    public virtual BankTbl? Bank { get; set; }

    [ForeignKey("ContributionBaseID")]
    [InverseProperty("CashCardTbls")]
    public virtual ContributionBaseTbl ContributionBase { get; set; } = null!;
}
