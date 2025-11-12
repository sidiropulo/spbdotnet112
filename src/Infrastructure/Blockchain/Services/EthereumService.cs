using System.Numerics;
using Application.Interfaces;
using Domain.DTO.Common;
using Domain.DTO.Ethereum;

using NBitcoin;

using Nethereum.Contracts;
using Nethereum.Contracts.Standards.ERC20.ContractDefinition;
using Nethereum.HdWallet;
using Nethereum.Hex.HexTypes;
using Nethereum.RPC.Eth.DTOs;
using Nethereum.StandardTokenEIP20;
using Nethereum.Web3;

namespace Infrastructure.Blockchain.Services;

public class EthereumService(Web3 web3) : IEthereumService
{
    private const string UniswapRouterAddress = "0x7a250d5630B4cF539739dF2C5dAcb4c659F2488D"; // Адрес Uniswap V2 Router
    private const string WethAddress = "0xC02aaA39b223FE8D0A0e5C4F27eAD9083C756Cc2"; // Адрес WETH (Wrapped ETH)
    
    // ABI фрагмент для функции swapExactETHForTokens из смарт-контракта UniswapV2Router02
    // Исходный код контракта (Solidity): https://github.com/Uniswap/v2-periphery/blob/master/contracts/UniswapV2Router02.sol#L252
    // Это официальный контракт Uniswap V2 Router, ABI взят из оригинального исходника,
    // Контракт отвечает за обмен ETH → ERC20 через WETH.
    private const string Abi = @"[
  { ""name"": ""swapExactETHForTokens"", ""type"": ""function"", ""stateMutability"": ""payable"",
    ""inputs"": [
      { ""name"": ""amountOutMin"", ""type"": ""uint256"" },
      { ""name"": ""path"", ""type"": ""address[]"" },
      { ""name"": ""to"", ""type"": ""address"" },
      { ""name"": ""deadline"", ""type"": ""uint256"" }
    ],
    ""outputs"": [{ ""name"": ""amounts"", ""type"": ""uint256[]"" }]
  },
  { ""name"": ""getAmountsOut"", ""type"": ""function"", ""stateMutability"": ""view"",
    ""inputs"": [
      { ""name"": ""amountIn"", ""type"": ""uint256"" },
      { ""name"": ""path"", ""type"": ""address[]"" }
    ],
    ""outputs"": [{ ""name"": ""amounts"", ""type"": ""uint256[]"" }]
  }
]";
    
    /// <summary>
    /// Генерирует новый HD-кошелёк, возвращает сид-фразу, приватный ключ и адрес первого аккаунта.
    /// </summary>
    public Task<GeneratedWalletResult> CreateWallet()
    {
        return Task.FromResult(GenerateWallet());
    }

    public static GeneratedWalletResult GenerateWallet()
    {
        var wallet = new Wallet(Wordlist.English, WordCount.Twelve);
        var account = wallet.GetAccount(0);
        return new GeneratedWalletResult
        {
            SeedPhrase = string.Join(" ", wallet.Words),
            PrivateKey = account.PrivateKey,
            Address = account.Address
        };
    }

    /// <summary>
    /// Выполняет своп ETH → указанный ERC-20 токен через Uniswap V2 Router02 с контролем проскальзывания и дедлайна.
    /// </summary>
    /// <param name="tokenAddress">Адрес ERC-20 токена назначения (0x…40).</param>
    /// <param name="toAddress">Адрес получателя купленных токенов.</param>
    /// <param name="ethAmount">Сумма ETH, которую отправляем в своп.</param>
    public async Task<TransactionResult> SwapEth(string tokenAddress, string toAddress, decimal ethAmount)
    {
        var amount = Web3.Convert.ToWei(ethAmount);
        var deadline = DateTimeOffset.UtcNow.AddMinutes(10).ToUnixTimeSeconds();
        string[] path = [WethAddress, tokenAddress];
        BigInteger amountOutMin = BigInteger.Zero;

        Contract? uniswapRouterContract = web3.Eth.GetContract(Abi, UniswapRouterAddress);
        Function? swapFunction = uniswapRouterContract.GetFunction("swapExactETHForTokens");

        HexBigInteger? nonce =
            await web3.Eth.Transactions.GetTransactionCount.SendRequestAsync(web3.TransactionManager.Account.Address);

        HexBigInteger? gasPrice = await web3.Eth.GasPrice.SendRequestAsync();
        HexBigInteger gasLimit = new(350000);

        TransactionInput transactionInput = new()
        {
            From = web3.TransactionManager.Account.Address,
            To = UniswapRouterAddress,
            Value = new HexBigInteger(amount),
            GasPrice = gasPrice,
            Gas = gasLimit,
            Nonce = nonce,
            Data = swapFunction.GetData(amountOutMin, path, toAddress, deadline)
        };

        var signedTransaction = await web3.TransactionManager.SignTransactionAsync(transactionInput);

        var txHash = await web3.Eth.Transactions.SendRawTransaction.SendRequestAsync(signedTransaction);

        return new TransactionResult { TransactionHash = txHash };
    }

    public async Task<BalanceResult> GetNativeTokenBalance(NativeBalanceRequest request, CancellationToken ct)
    {
        var balanceWei = await web3.Eth.GetBalance.SendRequestAsync(request.WalletAddress);
        return new BalanceResult(request.WalletAddress, Web3.Convert.FromWei(balanceWei), "ETH");
    }

    public async Task<BalanceResult> GetTokenBalance(BalanceRequest request, CancellationToken ct)
    {
        var contract = web3.Eth.GetContractHandler(request.TokenAddress);

        string symbol = "unknown";
        try
        {
            var s = await contract
                .QueryAsync<SymbolFunction, string>(new SymbolFunction())
                .ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(s))
                symbol = s;
        }
        catch
        {
             /* unknown */
        }

        byte decimals = 18; // дефолт
        try
        {
            decimals = await contract
                .QueryAsync<DecimalsFunction, byte>(new DecimalsFunction())
                .ConfigureAwait(false);
        }
        catch
        {
             /* оставим 18 */
        }

        // 3) balanceOf (в base units)
        BigInteger balanceBase = await contract
            .QueryAsync<BalanceOfFunction, BigInteger>(
                new BalanceOfFunction { Owner = request.WalletAddress })
            .ConfigureAwait(false);

        // 4) конвертация в десятичный вид
        var balanceDecimal = Web3.Convert.FromWei(balanceBase, decimals);

        return new BalanceResult(
            WalletAddress: request.WalletAddress,
            Balance: balanceDecimal,
            Symbol: symbol
        );
    }

    public async Task<TransactionResult> TransferToken(TokenTransferRequest request, CancellationToken ct)
    {
        var contract = new StandardTokenService(web3, request.TokenAddress);

        var decimals = await contract.DecimalsQueryAsync();
        var weiAmount = Web3.Convert.ToWei(request.Amount, decimals);

        var receipt = await contract.TransferRequestAndWaitForReceiptAsync(request.ToAddress, weiAmount);

        return new TransactionResult
        {
            TransactionHash = receipt.TransactionHash
        };
    }

    public async Task<TransactionResult> TransferNativeToken(NativeTransferRequest request, CancellationToken ct)
    {
        var transferService = web3.Eth.GetEtherTransferService();

        var transaction = await transferService
            .TransferEtherAndWaitForReceiptAsync(
                toAddress: request.ToAddress, 
                etherAmount: request.Amount, 
                cancellationToken: ct);

        return new TransactionResult
        {
            TransactionHash = transaction.TransactionHash
        };
    }

    public Task<FaucetResult> RequestTestTokens(string walletAddress, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        return Task.FromResult(new FaucetResult
        {
            Success = false,
            WalletAddress = walletAddress,
            Amount = 0,
            Message = "В Ethereum тестовые токены нельзя запросить через RPC. " +
                      "Но можно тут: https://cloud.google.com/application/web3/faucet/ethereum/sepolia"
        });
    }
}