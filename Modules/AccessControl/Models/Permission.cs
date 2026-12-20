using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using booking_app.Common.Entity;

namespace booking_app.Modules.AccessControl.Models;

[Table("Permission", Schema = "dbo")]
public class Permission : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("code")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("module")]
    public string? Module { get; set; }

    [MaxLength(250)]
    [Column("description")]
    public string? Description { get; set; }
}