using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace booking_app.Common.Entity;

[Table("StatusEntity", Schema = "dbo")]
public sealed class StatusEntity
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	[Column("id")]
	public int Id { get; set; }

	[Column("code")]
	public string? Code { get; set; }

	[Column("name")]
	public string? Name { get; set; }
}
