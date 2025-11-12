using Infrastructure.Blockchain.Services;
using Infrastructure.Configurations;
using Microsoft.Extensions.Caching.Memory;
using Nethereum.Signer;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;

namespace Infrastructure.Blockchain.Factories;

public static class Web3Factory
{
    private static readonly MemoryCache Cache = new(new MemoryCacheOptions());

    public static Web3 GetOrCreate(EthereumSettings ethSettings)
    {
        var rpcUrl = ethSettings.RpcUrl;

        var privateKey = Cache.GetOrCreate("EthereumPrivateKey", _ =>
        {
            var fromConfig = ethSettings.PrivateKey;
            if (!string.IsNullOrWhiteSpace(fromConfig))
            {
                return fromConfig;
            }

            var wallet = EthereumService.GenerateWallet();
            return wallet.PrivateKey;

        });

        //chain - mainnet.
        //sepolia - для тестирования
        var account = new Account(privateKey, Chain.MainNet);
        return new Web3(account, rpcUrl);
    }
}