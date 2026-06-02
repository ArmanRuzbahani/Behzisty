using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ContributionPurposeTbl")]
public partial class ContributionPurposeTbl
{
    [Key]
    public int ContributionPurposeID { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [InverseProperty("ContributionPurpose")]
    public virtual ICollection<ContributionBaseTbl> ContributionBaseTbls { get; set; } = new List<ContributionBaseTbl>();
}
