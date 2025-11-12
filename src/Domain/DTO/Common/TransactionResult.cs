namespace Domain.DTO.Common;

public record TransactionResult
{
    /// <summary>
    /// Хэш транзакции
    /// </summary>
    public required string TransactionHash { get; init; }
}
