namespace Domain.DTO.Common;

public record FaucetResult
{
    /// <summary>
    /// Статус запроса
    /// </summary>
    public required bool Success { get; init; }

    /// <summary>
    /// Сообщение о результате
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    /// Адрес кошелька
    /// </summary>
    public required string WalletAddress { get; init; }

    /// <summary>
    /// Количество полученных тестовых токенов
    /// </summary>
    public decimal Amount { get; init; }
}
