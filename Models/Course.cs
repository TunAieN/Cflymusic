using System;
using System.Collections.Generic;

namespace WebCflymusic.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Type { get; set; }

    public int? Price { get; set; }

    public int? DurationWeeks { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime? CreatedAtDatetime { get; set; }

    public virtual ICollection<CourseDetail> CourseDetails { get; set; } = new List<CourseDetail>();

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
}
