using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace learning_entity_framework.Entities;

// [Table("AppUsers")]
public class User
{
    public Guid Id { get; set; }

    // [Required]
    // [MaxLength(100)]
    public string Name { get; set; }

    // [Column("User_Email")]
    public string Email { get; set; }

    // [NotMapped]
    public string DisplayName => $"{Name} ({Email})";

    public virtual UserProfile UserProfile { get; set; }
    public virtual List<Order> Orders { get; set; }
}