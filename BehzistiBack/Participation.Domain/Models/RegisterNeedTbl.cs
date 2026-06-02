using System;
using System.Collections.Generic;

namespace Participation.Domain.Models;

public partial class RegisterNeedTbl
{
    public int Id { get; set; }

    public int CenterName { get; set; }

    public int ProvinceId { get; set; }

    public int CityId { get; set; }

    public int MainCategoryId { get; set; }

    public int SecondSubcategoryId { get; set; }

    public int ThirdSubcategoryId { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? ProductName { get; set; }

    public bool IsCheckByExpert { get; set; }
}
