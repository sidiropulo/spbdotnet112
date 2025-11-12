using System.Text.Json.Serialization;

using JetBrains.Annotations;

namespace Domain.DTO.Pinata;

//https://docs.pinata.cloud/api-reference/endpoint/upload-a-file
[UsedImplicitly]
public sealed record PinataUploadResponse(
    [property: JsonPropertyName("data")] UploadFileResult Data
);

public sealed class UploadFileResult
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("user_id")]
    public required string UserId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("size")]
    public long Size { get; init; }

    [JsonPropertyName("mime_type")]
    public string? MimeType { get; init; }

    [JsonPropertyName("cid")]
    public required string Cid { get; init; }

    [JsonPropertyName("network")]
    public string? Network { get; init; }
    
    [JsonPropertyName("group_id")]
    public string? GroupId { get; init; }

    [JsonPropertyName("number_of_files")]
    public int NumberOfFiles { get; init; }

    [JsonPropertyName("streamable")]
    public bool Streamable { get; init; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; init; }

    [JsonPropertyName("vectorized")]
    public bool Vectorized { get; init; }
    
    [JsonPropertyName("is_duplicate")]
    public bool IsDuplicate { get; init; }
}
