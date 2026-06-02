using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CancelReasonTbl")]
public partial class CancelReasonTbl
{
    [Key]
    public int CancelReasonID { get; set; }

    public string Description { get; set; } = null!;

    [InverseProperty("CancelReason")]
    public virtual ICollection<ContributionCancelRequestTbl> ContributionCancelRequestTbls { get; set; } = new List<ContributionCancelRequestTbl>();
}
