namespace Domain.DTO.Common;

public record GeneratedWalletResult
{
    public required string SeedPhrase { get; init; }
    public required string PrivateKey { get; init; }
    public required string Address { get; init; }
}