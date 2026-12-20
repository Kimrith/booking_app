using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using booking_app.Common.Entity;

namespace booking_app.Modules.AccessControl.Models;

[Table("Role", Schema = "dbo")]
public sealed class Role : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("code")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    [Column("description")]
    public string? Description { get; set; }
}
