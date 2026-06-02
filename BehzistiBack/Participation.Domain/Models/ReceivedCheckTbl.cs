using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ReceivedCheckTbl")]
public partial class ReceivedCheckTbl
{
    [Key]
    public int ReceivedCheckID { get; set; }

    public int ContributionBaseID { get; set; }

    public DateTime CheckDate { get; set; }

    [StringLength(50)]
    public string CheckSeries { get; set; } = null!;

    [StringLength(10)]
    public string? DonorNationalCode { get; set; }

    public bool AnonymousDonor { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey("ContributionBaseID")]
    [InverseProperty("ReceivedCheckTbls")]
    public virtual ContributionBaseTbl ContributionBase { get; set; } = null!;

    [InverseProperty("ReceivedCheck")]
    public virtual ICollection<FileTbl> FileTbls { get; set; } = new List<FileTbl>();
}
