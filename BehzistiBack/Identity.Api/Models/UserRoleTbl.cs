using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Models;

[Table("UserRoleTbl")]
public partial class UserRoleTbl
{
    [Key]
    public int UserRoleId { get; set; }

    [StringLength(200)]
    public string Role { get; set; } = null!;

    [InverseProperty("UserRole")]
    public virtual ICollection<UserTbl> UserTbls { get; set; } = new List<UserTbl>();
}
