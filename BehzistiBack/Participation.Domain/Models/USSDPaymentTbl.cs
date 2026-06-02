using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("USSDPaymentTbl")]
public partial class USSDPaymentTbl
{
    [Key]
    public int UssdPaymentID { get; set; }

    public int UssdID { get; set; }

    public int UssdPaymentMethodID { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [ForeignKey("UssdID")]
    [InverseProperty("USSDPaymentTbls")]
    public virtual USSDTbl Ussd { get; set; } = null!;

    [ForeignKey("UssdPaymentMethodID")]
    [InverseProperty("USSDPaymentTbls")]
    public virtual USSDPaymentMethodTbl UssdPaymentMethod { get; set; } = null!;
}
