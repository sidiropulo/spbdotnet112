using System.ComponentModel.DataAnnotations;

namespace Domain.DTO.Solana;

public sealed record CreateTokenRequest
{
    [property: Required]
    public string PrivateKey { get; init; } = default!;

    [property: Required, Range(0, 9)]
    public int Decimals { get; init; }

    [property: Required, Range(typeof(ulong), "1", "18446744073709551615")]
    public ulong Supply { get; init; }

    [property: Required, Url]
    public required string MetadataUri { get; init; }
}
