using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Models;

[Table("RealDonorTbl")]
[Index("NationalCode", Name = "UX_RealDonor_NationalCode", IsUnique = true)]
[Index("UserId", Name = "UX_RealDonor_UserId", IsUnique = true)]
public partial class RealDonorTbl
{
    [Key]
    public int RealId { get; set; }

    public int UserId { get; set; }

    [StringLength(10)]
    public string NationalCode { get; set; } = null!;

    [StringLength(10)]
    public string BirthDate { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
