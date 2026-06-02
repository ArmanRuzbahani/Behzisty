using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CashTbl")]
[Index("ContributionBaseID", Name = "UX_CashTbl_ContributionBaseID", IsUnique = true)]
public partial class CashTbl
{
    [Key]
    public int CashID { get; set; }

    public int ContributionBaseID { get; set; }

    public bool AnonymousDonor { get; set; }

    [StringLength(10)]
    public string? DonorNationalCode { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey("ContributionBaseID")]
    [InverseProperty("CashTbl")]
    public virtual ContributionBaseTbl ContributionBase { get; set; } = null!;
}
