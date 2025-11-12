using System.Collections.Concurrent;
using System.Threading.Channels;

using Infrastructure.Extensions;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Solnet.Rpc;
using Solnet.Rpc.Core.Sockets;
using Solnet.Rpc.Messages;
using Solnet.Rpc.Models;
using Solnet.Rpc.Types;

namespace Infrastructure.HostedServices;

public class SolanaListener(ILogger<SolanaListener> logger) : BackgroundService
{
    /// <summary>
    /// Адрес кошелька DEX биржи Raydium Mainnet
    /// https://solscan.io/account/675kPX9MHTjS2zt1qfr1NYHuzeLXfQM9H24wFSUt1Mp8
    /// </summary>
    private const string WalletPubkey = "675kPX9MHTjS2zt1qfr1NYHuzeLXfQM9H24wFSUt1Mp8";

    private readonly IStreamingRpcClient _streamingClient = ClientFactory.GetStreamingClient(Cluster.MainNet, logger);
    private readonly IRpcClient _rpcClient = ClientFactory.GetClient(Cluster.MainNet);

    private SubscriptionState? _logsSubscription;

    private readonly HashSet<string> _seen = [];
    private readonly TimeSpan _txDelay = TimeSpan.FromMilliseconds(150);
    private readonly TimeSpan _historyPollInterval = TimeSpan.FromSeconds(5);

    private readonly Channel<string> _sigQueue = Channel.CreateBounded<string>(
        new BoundedChannelOptions(capacity: 5000) { SingleReader = true, SingleWriter = false, FullMode = BoundedChannelFullMode.DropOldest });

    private readonly ConcurrentDictionary<string, SubscriptionState> _accountSubscriptions = new();
    private readonly ConcurrentDictionary<string, string?> _lastSeenSignatureByAddress = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _streamingClient.ConnectAsync();
        logger.Connected();

        await SubscribeWalletAllOpsAsync(WalletPubkey, stoppingToken);

        _ = Task.Run(() => TxWorkerAsync(stoppingToken), stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task SubscribeWalletAllOpsAsync(string walletPubkey, CancellationToken cancellationToken)
    {
        if (!_accountSubscriptions.ContainsKey(walletPubkey))
        {
            var sub = await _streamingClient.SubscribeAccountInfoAsync(
                walletPubkey,
                (s, resp) => HandleAccountInfo(walletPubkey, s, resp)
            );

            if (sub != null) _accountSubscriptions[walletPubkey] = sub;
            logger.AccountSubscribed(walletPubkey);
        }

        _logsSubscription ??= await _streamingClient.SubscribeLogInfoAsync(
            walletPubkey,
            (s, r) => HandleLogInfoForWallet(walletPubkey, s, r)
        );
        logger.LogsSubscribed(walletPubkey);

        _ = Task.Run(async () =>
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await PollSignaturesAndFetch(walletPubkey);
                }
                catch(Exception ex)
                {
                    logger.PollSignaturesFailed(walletPubkey, ex);
                }

                await Task.Delay(_historyPollInterval, cancellationToken);
            }
        }, cancellationToken);
    }

    private void HandleAccountInfo(string walletPubkey, SubscriptionState state, ResponseValue<AccountInfo> response)
    {
        if (response.Value == null)
            return;
        
        logger.AccountUpdate(state.State, walletPubkey, response.Value.Lamports);
    }

    private void HandleLogInfoForWallet(string walletPubkey, SubscriptionState state, ResponseValue<LogInfo> response)
    {
        if (response.Value == null) return;

        var sig = response.Value.Signature;
        logger.RealtimeTx(sig, state.State);

        if (_seen.Add(sig))
            _sigQueue.Writer.TryWrite(sig);

        _lastSeenSignatureByAddress[walletPubkey] = sig;
    }

    private async Task PollSignaturesAndFetch(string walletPubkey)
    {
        var lastSeen = _lastSeenSignatureByAddress.TryGetValue(walletPubkey, out var s) ? s : null;

        var resp = await _rpcClient.GetSignaturesForAddressAsync(
            walletPubkey,
            limit: 50,
            before: lastSeen,
            commitment: Commitment.Confirmed);

        if (!resp.WasSuccessful || resp.Result == null)
            return;

        foreach (var sig in resp.Result.Select(r => r.Signature).Take(200))
            if (_seen.Add(sig))
                _sigQueue.Writer.TryWrite(sig);

        if (resp.Result.Count > 0)
            _lastSeenSignatureByAddress[walletPubkey] = resp.Result.First().Signature;
    }

    private async Task TxWorkerAsync(CancellationToken ct)
    {
        logger.TxWorkerStarted();

        while (!ct.IsCancellationRequested)
        {
            string sig;
            try
            {
                sig = await _sigQueue.Reader.ReadAsync(ct);
            }
            catch { break; }

            await Task.Delay(_txDelay, ct);
            
            // можно выбрать тип блока по которому будем смотреть транзакции - default = Commitment.Finalized
            var resp = await _rpcClient.GetTransactionAsync(sig /*, Commitment.Finalized/Confirmed/Processed*/);
            if (!resp.WasSuccessful || resp.Result == null)
                continue;

            var tx = resp.Result;
            logger.TxFetched(sig, tx.Slot, tx.Meta?.Error?.ToString());

            if (tx.Meta?.LogMessages == null)
            {
                continue;
            }

            foreach (var log in tx.Meta.LogMessages)
            {
                if (log.Contains("Transfer") ||
                    log.Contains("Swap") ||
                    log.Contains("Initialize") ||
                    log.Contains("CloseAccount") ||
                    log.Contains("SyncNative"))
                {
                    logger.KeyOp(log);
                }
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        foreach (var kv in _accountSubscriptions)
            await _streamingClient.UnsubscribeAsync(kv.Value);

        if (_logsSubscription != null)
            await _streamingClient.UnsubscribeAsync(_logsSubscription);

        await _streamingClient.DisconnectAsync();
        logger.Disconnected();

        await base.StopAsync(cancellationToken);
    }
}