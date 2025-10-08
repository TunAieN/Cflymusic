using System;
using System.Collections.Generic;

namespace WebCflymusic.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    public int? Role { get; set; }

    public string? Phone { get; set; }

    public DateTime? CreatedAtDatetime { get; set; }
}
