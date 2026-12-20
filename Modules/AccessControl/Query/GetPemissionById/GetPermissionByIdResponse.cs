namespace booking_app.Modules.AccessControl.Query.GetPemissionById;

using System.Text.Json.Serialization;

public class GetPermissionByIdResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("module")]
    public string? Module { get; set; }
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; }
    [JsonPropertyName("create_date")]
    public DateTime CreateDate { get; set; }
    [JsonPropertyName("create_by")]
    public int? CreateBy { get; set; }
    [JsonPropertyName("update_date")]
    public DateTime? UpdateDate { get; set; }
    [JsonPropertyName("update_by")]
    public int? UpdateBy { get; set; }
    [JsonPropertyName("delete_date")]
    public DateTime? DeleteDate { get; set; }
    [JsonPropertyName("delete_by")]
    public int? DeleteBy { get; set; }
}
