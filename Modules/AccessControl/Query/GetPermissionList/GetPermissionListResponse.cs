using System.Text.Json.Serialization;

namespace booking_app.Modules.AccessControl.Query.GetPermissionList;

public sealed record GetPermissionListResponse
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("module")]
    public string? Module { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("create_date")]
    public DateTime CreateDate { get; init; }

    [JsonPropertyName("create_by")]
    public int? CreateBy { get; init; }

    [JsonPropertyName("update_date")]
    public DateTime? UpdateDate { get; init; }

    [JsonPropertyName("update_by")]
    public int? UpdateBy { get; init; }

    [JsonPropertyName("delete_date")]
    public DateTime? DeleteDate { get; init; }

    [JsonPropertyName("delete_by")]
    public int? DeleteBy { get; init; }
}
