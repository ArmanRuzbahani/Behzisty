using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("SubItemCategoryTbl")]
public partial class SubItemCategoryTbl
{
    [Key]
    public int SubItemCategoryID { get; set; }

    public string? Description { get; set; }

    [InverseProperty("SubItemCategory")]
    public virtual ICollection<NonCashTbl> NonCashTbls { get; set; } = new List<NonCashTbl>();
}
