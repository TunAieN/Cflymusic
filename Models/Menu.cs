using System;
using System.Collections.Generic;

namespace WebCflymusic.Models;

public partial class Menu
{
    public int MenuId { get; set; }

    public string? Title { get; set; }

    public int? ParentId { get; set; }

    public string? Url { get; set; }

    public int? SortOrder { get; set; }

    public bool Status { get; set; }
}
