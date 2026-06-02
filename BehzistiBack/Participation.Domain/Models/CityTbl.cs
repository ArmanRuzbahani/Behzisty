using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Participation.Domain.Models;

[Table("CityTbl")]
public partial class CityTbl
{
    [Key]
    public int CityID { get; set; }

    [StringLength(250)]
    public string? CityName { get; set; }

    public int? CountryID { get; set; }
}
