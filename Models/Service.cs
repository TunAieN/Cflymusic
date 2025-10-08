using System;
using System.Collections.Generic;

namespace WebCflymusic.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public int? Price { get; set; }

    public string? ImageUrl { get; set; }

    public DateOnly? CreatedAtDatetime { get; set; }
}
