namespace learning_entity_framework.Entities;

public class Course
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public virtual List<Enrollment> Enrollments { get; set; }
}