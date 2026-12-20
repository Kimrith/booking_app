using booking_app.Common.Entity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace booking_app.Modules.AccessControl.Models;

[Table("UserPermission", Schema = "dbo")]
[PrimaryKey(nameof(UserId), nameof(PermissionId))]
public class UserPermission : BaseEntity
{
    [Column("user_id")]
    public int UserId { get; set; }
    [Column("permission_id")]
    public int PermissionId { get; set; }
    [Column("is_granted")]
    public bool IsGranted { get; set; } = true;
}