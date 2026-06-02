using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("NonCashTbl")]
public partial class NonCashTbl
{
    [Key]
    public int NonCashID { get; set; }

    public int ContributionBaseID { get; set; }

    public int MainItemCategoryID { get; set; }

    public int SubItemCategoryID { get; set; }

    public string? ItemName { get; set; }

    public int UnitAmount { get; set; }

    public int? TotalValue { get; set; }

    public bool AnonymousDonor { get; set; }

    [StringLength(10)]
    public string? DonorNationalCode { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey("ContributionBaseID")]
    [InverseProperty("NonCashTbls")]
    public virtual ContributionBaseTbl ContributionBase { get; set; } = null!;

    [ForeignKey("MainItemCategoryID")]
    [InverseProperty("NonCashTbls")]
    public virtual MainItemCategoryTbl MainItemCategory { get; set; } = null!;

    [ForeignKey("SubItemCategoryID")]
    [InverseProperty("NonCashTbls")]
    public virtual SubItemCategoryTbl SubItemCategory { get; set; } = null!;
}
