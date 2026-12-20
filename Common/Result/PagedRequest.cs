using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace booking_app.Common.Result;

public class PagedRequest
{
    [FromQuery(Name = "page_number")]
    [JsonPropertyName("page_number")]
    public int PageNumber { get; set; } = 1;

    [FromQuery(Name = "page_size")]
    [JsonPropertyName("page_size")]
    public int PageSize { get; set; } = 10;
}