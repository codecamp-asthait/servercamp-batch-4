namespace learning_entity_framework.Entities;

public class UserProfile
{
    public Guid Id { get; set; }
    public string Address { get; set; }
    public Guid UserId { get; set; }
    public virtual User User { get; set; }
}