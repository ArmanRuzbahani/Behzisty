using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("UserRoleTbl")]
public partial class UserRoleTbl
{
    [Key]
    public int UserRoleId { get; set; }

    [StringLength(200)]
    public string Role { get; set; } = null!;

    [InverseProperty("CurrentRole")]
    public virtual ICollection<ContributionCancelRequestTbl> ContributionCancelRequestTbls { get; set; } = new List<ContributionCancelRequestTbl>();

    [InverseProperty("CurrentRole")]
    public virtual ICollection<PaymentCancelRequestTbl> PaymentCancelRequestTbls { get; set; } = new List<PaymentCancelRequestTbl>();

    [InverseProperty("UserRole")]
    public virtual ICollection<UserTbl> UserTbls { get; set; } = new List<UserTbl>();
}
