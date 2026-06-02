using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ShoppingCardTbl")]
public partial class ShoppingCardTbl
{
    [Key]
    public int ShoppingCardID { get; set; }

    public int ContributionBaseID { get; set; }

    public int? SumAmount { get; set; }

    public int CountCard { get; set; }

    public DateTime ExpireDate { get; set; }

    public int ShoppingID { get; set; }

    public bool AnonymousDonor { get; set; }

    [StringLength(10)]
    public string? DonorNationalCode { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey("ContributionBaseID")]
    [InverseProperty("ShoppingCardTbls")]
    public virtual ContributionBaseTbl ContributionBase { get; set; } = null!;

    [ForeignKey("ShoppingID")]
    [InverseProperty("ShoppingCardTbls")]
    public virtual ShoppingTbl Shopping { get; set; } = null!;
}
