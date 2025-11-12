namespace Domain.DTO.Common;

public record BalanceRequest(
    string WalletAddress,
    string TokenAddress);