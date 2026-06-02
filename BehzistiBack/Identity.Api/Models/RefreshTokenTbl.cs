using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Models;

[Table("RefreshTokenTbl")]
public partial class RefreshTokenTbl
{
    [Key]
    public int TokenID { get; set; }

    public int UserID { get; set; }

    [MaxLength(32)]
    public byte[] TokenHash { get; set; } = null!;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    [StringLength(300)]
    public string? UserAgent { get; set; }

    [StringLength(50)]
    public string? IpAddress { get; set; }
}
