using Microsoft.Extensions.Logging;

using Solnet.Rpc.Core.Sockets;

namespace Infrastructure.Extensions;

public static class SolanaListenerLoggerExtension
{
    private static readonly Action<ILogger, Exception?> ConnectedMessage =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(1000, "SolanaConnected"),
            "Connected to Solana WebSocket");

    private static readonly Action<ILogger, string, Exception?> LogsSubscribedMessage =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(1001, "LogsSubscribed"),
            "Subscribed logs mentions for {Wallet}");

    private static readonly Action<ILogger, string, Exception?> AccountSubscribedMessage =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(1002, "AccountSubscribed"),
            "Subscribed account info for {Wallet}");

    private static readonly Action<ILogger, SubscriptionStatus, string, ulong, Exception?> AccountUpdateMessage =
        LoggerMessage.Define<SubscriptionStatus, string, ulong>(
            LogLevel.Information,
            new EventId(1003, "AccountUpdate"),
            "Account update {Status} {Wallet} lamports={Lamports}");

    private static readonly Action<ILogger, string, SubscriptionStatus, Exception?> RealtimeTxMessage =
        LoggerMessage.Define<string, SubscriptionStatus>(
            LogLevel.Information,
            new EventId(1004, "RealtimeTx"),
            "> Realtime tx Sig={Sig} status={Status}");

    private static readonly Action<ILogger, string, ulong, string?, Exception?> TxFetchedMessage =
        LoggerMessage.Define<string, ulong, string?>(
            LogLevel.Information,
            new EventId(1005, "TxFetched"),
            "[TX] {Sig} slot={Slot} err={Err}");

    private static readonly Action<ILogger, Exception?> TxWorkerStartedMessage =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(1006, "TxWorkerStarted"),
            "Tx worker started.");

    private static readonly Action<ILogger, Exception?> DisconnectedMessage =
        LoggerMessage.Define(
            LogLevel.Information,
            new EventId(1007, "SolanaDisconnected"),
            "Disconnected WebSocket");

    private static readonly Action<ILogger, string, Exception?> KeyOpMessage =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(1008, "KeyOperation"),
            "  {Log}");

    private static readonly Action<ILogger, string, Exception> PollSignaturesFailedMessage =
        LoggerMessage.Define<string>(
            LogLevel.Warning,
            new EventId(1009, "PollSignaturesFailed"),
            "Failed to poll signatures for {Wallet}");
        
    public static void Connected(this ILogger logger)
        => ConnectedMessage(logger, null);

    public static void LogsSubscribed(this ILogger logger, string wallet)
        => LogsSubscribedMessage(logger, wallet, null);

    public static void AccountSubscribed(this ILogger logger, string wallet)
        => AccountSubscribedMessage(logger, wallet, null);

    public static void AccountUpdate(this ILogger logger, SubscriptionStatus status, string wallet, ulong lamports)
        => AccountUpdateMessage(logger, status, wallet, lamports, null);

    public static void RealtimeTx(this ILogger logger, string sig, SubscriptionStatus status)
        => RealtimeTxMessage(logger, sig, status, null);

    public static void TxFetched(this ILogger logger, string sig, ulong slot, string? err)
        => TxFetchedMessage(logger, sig, slot, err, null);

    public static void TxWorkerStarted(this ILogger logger)
        => TxWorkerStartedMessage(logger, null);

    public static void Disconnected(this ILogger logger)
        => DisconnectedMessage(logger, null);

    public static void KeyOp(this ILogger logger, string log)
        => KeyOpMessage(logger, log, null);
    
    public static void PollSignaturesFailed(this ILogger logger, string wallet, Exception ex)
        => PollSignaturesFailedMessage(logger, wallet, ex);
}