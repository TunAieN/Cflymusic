using System;
using System.Collections.Generic;

namespace WebCflymusic.Models;

public partial class Instructor
{
    public int InstructorId { get; set; }

    public string? FullName { get; set; }

    public string? Sex { get; set; }

    public string? AvatarUrl { get; set; }

    public string? Email { get; set; }

    public string? GraduatedFrom { get; set; }

    public string? Bio { get; set; }

    public int? CourseId { get; set; }

    public virtual Course? Course { get; set; }
}
