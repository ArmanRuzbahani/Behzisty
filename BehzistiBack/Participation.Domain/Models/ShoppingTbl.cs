using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("ShoppingTbl")]
public partial class ShoppingTbl
{
    [Key]
    public int ShoppingID { get; set; }

    public string? Description { get; set; }

    [InverseProperty("Shopping")]
    public virtual ICollection<ShoppingCardTbl> ShoppingCardTbls { get; set; } = new List<ShoppingCardTbl>();
}
