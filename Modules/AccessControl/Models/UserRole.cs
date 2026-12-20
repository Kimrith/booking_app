using booking_app.Common.Entity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace booking_app.Modules.AccessControl.Models;

[Table("UserRole", Schema = "dbo")]
[PrimaryKey(nameof(UserId), nameof(RoleId))]
public class UserRole : BaseEntity
{
    [Column("user_id")]
    public int UserId { get; set; }

    [Column("role_id")]
    public int RoleId { get; set; }
}
