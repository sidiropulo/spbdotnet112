using Domain.DTO.Base;
using Domain.DTO.Common;

namespace Application.Interfaces;

/// <summary>
/// Базовые операции для Solana/EVM-подобных сетей.
/// Реализации: EthereumService, SolanaService.
/// </summary>
public interface IBlockchainService<in TTransferRequest>
    where TTransferRequest : NativeTransferRequestBase
{
    /// <summary>Создать кошелек</summary>
    Task<GeneratedWalletResult> CreateWallet();

    /// <summary>Получить баланс нативного токена по адресу кошелька </summary>
    Task<BalanceResult> GetNativeTokenBalance(NativeBalanceRequest request, CancellationToken ct = default);

    /// <summary>Получить баланс токена по адресу кошелька</summary>
    Task<BalanceResult> GetTokenBalance(BalanceRequest request, CancellationToken ct = default);

    /// <summary>Перевести нативный токен </summary>
    Task<TransactionResult> TransferNativeToken(TTransferRequest request, CancellationToken ct = default);

    /// <summary>Перевести токен </summary>
    Task<TransactionResult> TransferToken(TokenTransferRequest request, CancellationToken ct = default);
    
    /// <summary>Запросить токены в тестовой сети </summary>
    Task<FaucetResult> RequestTestTokens(string walletAddress, CancellationToken ct = default);
}