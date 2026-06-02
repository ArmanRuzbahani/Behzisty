using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("RejectTbl")]
public partial class RejectTbl
{
    [Key]
    public int RejectID { get; set; }

    public int ReasonRejectID { get; set; }

    public int CintributionBaseID { get; set; }

    public string? Description { get; set; }

    public int UserID { get; set; }

    public DateTime RequestedAt { get; set; }

    public byte RejectLevel { get; set; }

    [InverseProperty("Reject")]
    public virtual ICollection<FileTbl> FileTbls { get; set; } = new List<FileTbl>();

    [ForeignKey("ReasonRejectID")]
    [InverseProperty("RejectTbls")]
    public virtual ReasonRejectTbl ReasonReject { get; set; } = null!;

    [ForeignKey("UserID")]
    [InverseProperty("RejectTbls")]
    public virtual UserTbl User { get; set; } = null!;
}
