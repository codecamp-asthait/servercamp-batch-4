namespace learning_entity_framework.Entities;

public class Student
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public virtual List<Enrollment> Enrollments { get; set; }
}