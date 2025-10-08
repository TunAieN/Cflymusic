using System;
using System.Collections.Generic;

namespace WebCflymusic.Models;

public partial class News
{
    public int NewsId { get; set; }

    public string? Title { get; set; }

    public string? Slug { get; set; }

    public string? Content { get; set; }

    public string? ImageUrl { get; set; }

    public int? AuthorId { get; set; }

    public DateOnly? PublishedAtDatetime { get; set; }
}
