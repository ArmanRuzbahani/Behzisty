using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("UserTbl")]
[Index("Mobile", Name = "UQ__UserTbl__6FAE0782508B3399", IsUnique = true)]
public partial class UserTbl
{
    [Key]
    public int UserId { get; set; }

    [StringLength(11)]
    public string Mobile { get; set; } = null!;

    public bool UserType { get; set; }

    public bool? DonorType { get; set; }

    public int? OrganizationId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    [MaxLength(64)]
    public byte[] PasswordHash { get; set; } = null!;

    [MaxLength(16)]
    public byte[] PasswordSalt { get; set; } = null!;

    public DateTime PasswordSetAtUtc { get; set; }

    public int UserRoleId { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<ContributionBaseTbl> ContributionBaseTbls { get; set; } = new List<ContributionBaseTbl>();

    [InverseProperty("User")]
    public virtual ICollection<ContributionCancelHistoryTbl> ContributionCancelHistoryTbls { get; set; } = new List<ContributionCancelHistoryTbl>();

    [InverseProperty("User")]
    public virtual ICollection<ContributionCancelRequestTbl> ContributionCancelRequestTbls { get; set; } = new List<ContributionCancelRequestTbl>();

    [ForeignKey("UserRoleId")]
    [InverseProperty("UserTbls")]
    public virtual UserRoleTbl UserRole { get; set; } = null!;
}
