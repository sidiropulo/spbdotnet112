using Infrastructure.Blockchain.Events;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Nethereum.JsonRpc.Client;
using Nethereum.RPC.Eth.DTOs;
using Nethereum.Web3;

namespace Infrastructure.HostedServices;

public class EthereumListener(ILogger<EthereumListener> logger, Web3 web3) :  BackgroundService
{
    private const string UsdcContractAddress = "0xA0b86991c6218b36c1d19D4a2e9Eb0cE3606eB48";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var transferEvent = web3.Eth.GetEvent<TransferEvent>(UsdcContractAddress);

        var filterInput = transferEvent.CreateFilterInput(
            fromBlock: BlockParameter.CreateLatest(),
            toBlock: BlockParameter.CreateLatest()
        );
    
        // Создаём фильтр для отслеживания событий
        var filterId = await transferEvent.CreateFilterAsync(filterInput);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var eventLogs = await transferEvent.GetFilterChangesAsync(filterId);
                // Получаем новые события Transfer с последнего запроса
                foreach (var eventLog in eventLogs)
                {
                    // Загружаем полный блок по номеру из события
                    await web3.Eth.Blocks.GetBlockWithTransactionsByNumber
                        .SendRequestAsync(eventLog.Log.BlockNumber);

                    /*
                    или можно json вытащить
                    var json = JsonConvert.SerializeObject(eventLog.Log, Formatting.Indented);
                    logger.LogInformation(json);
                    */

                    logger.LogInformation(
                        "Transfer event: block={Block} tx={Tx} from={From} to={To} value={Value}",
                        eventLog.Log.BlockNumber,
                        eventLog.Log.TransactionHash,
                        eventLog.Event?.From,
                        eventLog.Event?.To,
                        eventLog.Event?.Value
                    );
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (RpcResponseException rpcEx)
            {
                // Транзиентные RPC ошибки: подождать и продолжить
                logger.LogWarning(rpcEx, "RPC error while scanning logs. Will retry.");
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in Transfer listener");
            }
        }

        // Удаляем фильтр с ноды
        await web3.Eth.Filters.UninstallFilter.SendRequestAsync(filterId);
    }
}