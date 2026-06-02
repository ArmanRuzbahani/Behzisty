using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Models;

[Table("OtpRequestTbl", Schema = "ide")]
public partial class OtpRequestTbl
{
    [Key]
    [Column("RequestID")]
    public int RequestId { get; set; }

    [StringLength(11)]
    public string Mobile { get; set; } = null!;

    [MaxLength(32)]
    public byte[] CodeHash { get; set; } = null!;

    public DateTime ExpiresAtUtc { get; set; }

    public int AttemptCount { get; set; }

    public bool IsUsed { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
