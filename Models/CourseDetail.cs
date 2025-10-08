using System;
using System.Collections.Generic;

namespace WebCflymusic.Models;

public partial class CourseDetail
{
    public int DetailId { get; set; }

    public int? CourseId { get; set; }

    public int? DurationMonths { get; set; }

    public int? NumberOfSessions { get; set; }

    public string? Levels { get; set; }

    public string? Format { get; set; }

    public string? DiscountNote { get; set; }

    public int? PriceOriginal { get; set; }

    public int? PriceDiscount { get; set; }

    public int? DiscountPercent { get; set; }

    public virtual Course? Course { get; set; }
}
