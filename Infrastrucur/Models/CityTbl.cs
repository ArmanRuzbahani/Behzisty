using System;
using System.Collections.Generic;

namespace Infrastrucur.Models;

public partial class CityTbl
{
    public int CityId { get; set; }

    public string? CityName { get; set; }

    public int? CountryId { get; set; }
}
