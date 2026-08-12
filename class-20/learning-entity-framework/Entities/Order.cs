namespace learning_entity_framework.Entities;

public class Order
{
    public Guid Id { get; set; }
    public decimal Total { get; set; }
    public Guid UserId { get; set; }
    public virtual User User { get; set; }
}