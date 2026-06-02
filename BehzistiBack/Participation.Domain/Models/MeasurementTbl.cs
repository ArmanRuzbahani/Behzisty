using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("MeasurementTbl")]
public partial class MeasurementTbl
{
    [Key]
    public int MeasurementId { get; set; }

    [StringLength(500)]
    public string Title { get; set; } = null!;

    public bool IsActive { get; set; }
}
