using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("BankTbl")]
public partial class BankTbl
{
    [Key]
    public int BankID { get; set; }

    public string? Description { get; set; }

    [InverseProperty("Bank")]
    public virtual ICollection<CashCardTbl> CashCardTbls { get; set; } = new List<CashCardTbl>();
}
