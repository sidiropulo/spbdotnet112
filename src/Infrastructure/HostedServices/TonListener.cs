using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.HostedServices;

// Пример того, как можно взаимодействовать с блокчейном без библиотек
public class TonListener(ILogger<TonListener> logger) : BackgroundService
{
    private const string StreamUrl = "https://tonapi.io/v2/sse/accounts/transactions?accounts=ALL&operations=JettonTransfer";

    private readonly HttpClient _http = new()
    {
        Timeout = Timeout.InfiniteTimeSpan
    };

    private CancellationTokenSource? _linkedCts;


    public override Task StartAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Starting TON SSE listener…");

        _http.DefaultRequestHeaders.Accept.Clear();
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

        return base.StartAsync(stoppingToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        _linkedCts = cts;

        while (!cts.IsCancellationRequested)
        {
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, StreamUrl);
                using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cts.Token);

                resp.EnsureSuccessStatusCode();
                logger.LogInformation("Connected to TON SSE.");

                await using var body = await resp.Content.ReadAsStreamAsync(cts.Token);
                using var reader = new StreamReader(body, Encoding.UTF8);

                string? eventType = null;

                while (!reader.EndOfStream && !cts.IsCancellationRequested)
                {
                    var line = await reader.ReadLineAsync(stoppingToken);
                    if (line is null) continue;
                    if (line.Length == 0)
                    {
                        eventType = null;
                        continue;
                    }

                    if (line.StartsWith("event: "))
                    {
                        eventType = line["event: ".Length..].Trim();
                    }
                    else if (line.StartsWith("data: "))
                    {
                        switch (eventType)
                        {
                            case "message":
                                {
                                    var json = line["data: ".Length..];
                                    try
                                    {
                                        using var doc = JsonDocument.Parse(json);
                                        var root = doc.RootElement;

                                        var accountId = root.GetProperty("account_id").GetString();
                                        var lt = root.GetProperty("lt").GetInt64();
                                        var txHash = root.GetProperty("tx_hash").GetString();

                                        logger.LogInformation(
                                            "TON JettonTransfer\n  Account: {Account}\n  LT: {Lt}\n  Tx: {TxHash}",
                                            accountId, lt, txHash
                                        );
                                    }
                                    catch (Exception ex)
                                    {
                                        logger.LogWarning(ex, "Failed to parse SSE message: {Json}", json);
                                    }

                                    break;
                                }
                            case "heartbeat":
                                logger.LogDebug("TON SSE heartbeat");
                                break;
                        }
                    }
                }
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "TON SSE stream error. Reconnecting in 3s…");
                await Task.Delay(TimeSpan.FromSeconds(3), cts.Token);
            }
        }
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        try
        {
            _linkedCts?.Cancel();
        }
        catch
        {
             /* TODO: coming soon... */
        }
        logger.LogInformation("Stopping TON SSE listener.");
        return base.StopAsync(cancellationToken);
    }
}
