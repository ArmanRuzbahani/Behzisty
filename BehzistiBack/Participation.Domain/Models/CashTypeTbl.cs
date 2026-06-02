using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CashTypeTbl")]
public partial class CashTypeTbl
{
    [Key]
    public int CashTyeID { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [InverseProperty("CashType")]
    public virtual ICollection<ContributionBaseTbl> ContributionBaseTbls { get; set; } = new List<ContributionBaseTbl>();
}
