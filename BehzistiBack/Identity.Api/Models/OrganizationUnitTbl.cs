using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Models;

[Table("OrganizationUnitTbl")]
public partial class OrganizationUnitTbl
{
    [Key]
    public int OrganizationID { get; set; }

    public int? ParentID { get; set; }

    public byte Access { get; set; }

    [StringLength(50)]
    public string Code { get; set; } = null!;

    [StringLength(200)]
    public string Title { get; set; } = null!;

    public bool IsActive { get; set; }

    [InverseProperty("Organization")]
    public virtual ICollection<UserTbl> UserTbls { get; set; } = new List<UserTbl>();
}
