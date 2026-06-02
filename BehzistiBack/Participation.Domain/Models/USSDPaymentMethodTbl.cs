using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("USSDPaymentMethodTbl")]
public partial class USSDPaymentMethodTbl
{
    [Key]
    public int UssdPaymentMethodID { get; set; }

    public string Description { get; set; } = null!;

    [InverseProperty("UssdPaymentMethod")]
    public virtual ICollection<USSDPaymentTbl> USSDPaymentTbls { get; set; } = new List<USSDPaymentTbl>();
}
