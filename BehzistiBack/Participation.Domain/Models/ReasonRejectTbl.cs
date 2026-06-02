using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ReasonRejectTbl")]
public partial class ReasonRejectTbl
{
    [Key]
    public int ReasonRejectID { get; set; }

    public string Description { get; set; } = null!;

    [InverseProperty("RejectReason")]
    public virtual ICollection<ContributionCancelRequestTbl> ContributionCancelRequestTbls { get; set; } = new List<ContributionCancelRequestTbl>();
}
