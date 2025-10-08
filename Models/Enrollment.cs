using System;
using System.Collections.Generic;

namespace WebCflymusic.Models;

public partial class Enrollment
{
    public int EnrollmentId { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public int? CourseId { get; set; }

    public string? LearningType { get; set; }

    public string? Location { get; set; }

    public string? Message { get; set; }

    public string? Status { get; set; }

    public DateOnly? RegisteredAtDatetime { get; set; }

    public virtual Course? Course { get; set; }
}
