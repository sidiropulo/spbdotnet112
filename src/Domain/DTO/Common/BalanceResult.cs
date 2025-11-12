namespace Domain.DTO.Common;

public record BalanceResult(
    string WalletAddress,
    decimal Balance,
    string Symbol);