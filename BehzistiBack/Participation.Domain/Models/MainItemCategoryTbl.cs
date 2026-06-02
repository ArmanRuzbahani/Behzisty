using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("MainItemCategoryTbl")]
public partial class MainItemCategoryTbl
{
    [Key]
    public int MainItemCategoryID { get; set; }

    public string ActivityDescription { get; set; } = null!;

    [InverseProperty("MainItemCategory")]
    public virtual ICollection<NonCashTbl> NonCashTbls { get; set; } = new List<NonCashTbl>();
}
