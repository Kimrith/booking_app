using System.Text.Json.Serialization;

namespace booking_app.Common.Result;

public sealed class PagedResult<T>
{
    [JsonPropertyName("items")]
    public IReadOnlyList<T> Items { get; init; } = [];

    [JsonPropertyName("total_count")]
    public int TotalCount { get; init; }

    [JsonPropertyName("page_number")]
    public int PageNumber { get; init; }

    [JsonPropertyName("page_size")]
    public int PageSize { get; init; }

    [JsonPropertyName("total_pages")]
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;

    [JsonPropertyName("has_previous_page")]
    public bool HasPreviousPage => PageNumber > 1;

    [JsonPropertyName("has_next_page")]
    public bool HasNextPage => PageNumber < TotalPages;
}