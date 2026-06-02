using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Models;

[Table("LegalDonorTbl")]
[Index("NationalId", Name = "UX_LegalDonor_NationalId", IsUnique = true)]
[Index("UserId", Name = "UX_LegalDonor_UserId", IsUnique = true)]
public partial class LegalDonorTbl
{
    [Key]
    public int LegalId { get; set; }

    public int UserId { get; set; }

    [StringLength(11)]
    public string NationalId { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("LegalDonorTbl")]
    public virtual UserTbl User { get; set; } = null!;
}
