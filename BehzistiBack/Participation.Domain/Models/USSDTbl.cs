using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("USSDTbl")]
public partial class USSDTbl
{
    [Key]
    public int UssdID { get; set; }

    public int ContributionBaseID { get; set; }

    public DateTime EndDate { get; set; }

    public bool AnonymousDonor { get; set; }

    [StringLength(10)]
    public string? DonorNationalCode { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey("ContributionBaseID")]
    [InverseProperty("USSDTbls")]
    public virtual ContributionBaseTbl ContributionBase { get; set; } = null!;

    [InverseProperty("Ussd")]
    public virtual ICollection<USSDPaymentTbl> USSDPaymentTbls { get; set; } = new List<USSDPaymentTbl>();
}
