using System.ComponentModel.DataAnnotations.Schema;

namespace booking_app.Common.Entity;

public abstract class BaseEntity
{
    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("create_date")]
    public DateTime CreateDate { get; set; } = DateTime.UtcNow;

    [Column("create_by")]
    public int? CreateBy { get; set; }

    [Column("update_date")]
    public DateTime? UpdateDate { get; set; }

    [Column("update_by")]
    public int? UpdateBy { get; set; }

    [Column("delete_date")]
    public DateTime? DeleteDate { get; set; }

    [Column("delete_by")]
    public int? DeleteBy { get; set; }
}
