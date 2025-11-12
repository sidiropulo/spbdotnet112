namespace Domain.DTO.Solana;

public record CreateTokenResult
{
    /// <summary>Адрес нового mint-а</summary>
    public required string MintAddress { get; init; }

    /// <summary>Associated Token Account</summary>
    public required string Ata { get; init; }

    /// <summary>Количество заминченных единиц (с учётом десятичных)</summary>
    public ulong Supply { get; init; }

    /// <summary>Число десятичных знаков токена</summary>
    public int Decimals { get; init; }

    /// <summary>Адрес authority</summary>
    public required string Authority { get; init; }

    /// <summary>Хэш транзакции создания</summary>
    public required string TxHash { get; init; }
}