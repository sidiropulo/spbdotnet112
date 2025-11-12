using Application.Interfaces;
using Domain.DTO.Common;
using Domain.DTO.Solana;
using Solnet.Metaplex.NFT.Library;
using Solnet.Programs;
using Solnet.Rpc;
using Solnet.Rpc.Builders;
using Solnet.Rpc.Types;
using Solnet.Wallet;
using Solnet.Wallet.Bip39;
using Solnet.Wallet.Utilities;

namespace Infrastructure.Blockchain.Services;

public class SolanaService : ISolanaService
{
    private readonly IRpcClient _rpcClient = ClientFactory.GetClient(Cluster.TestNet);

    private static bool IsMainnet(IRpcClient rpc)
    {
        return rpc.NodeAddress?.Host.Contains("mainnet", StringComparison.InvariantCultureIgnoreCase) == true;
    }
    
    public Task<GeneratedWalletResult> CreateWallet()
    {
        var mnemonic = new Mnemonic(WordList.English, WordCount.Twelve);
        var wallet = new Wallet(mnemonic);
        var account = wallet.GetAccount(0);

        var response = new GeneratedWalletResult
        {
            SeedPhrase = mnemonic.ToString(),
            Address = account.PublicKey,
            PrivateKey = Encoders.Base58.EncodeData(account.PrivateKey.KeyBytes)
        };

        return Task.FromResult(response);
    }

    public Task<TransactionResult> TransferToken(TokenTransferRequest request, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async Task<FaucetResult> RequestTestTokens(string walletAddress, CancellationToken ct)
    {
        if (IsMainnet(_rpcClient))
        {
            return new FaucetResult
            {
                Success = false,
                WalletAddress = walletAddress,
                Amount = 0,
                Message = "Airdrop недоступен в Mainnet."
            };
        }
        
        var response = await _rpcClient.RequestAirdropAsync(new PublicKey(walletAddress), 1_000_000_000);
        if (response.WasSuccessful)
        {
            return new FaucetResult
            {
                Success = true,
                WalletAddress = walletAddress,
                Amount = 1,
                Message = response.RawRpcResponse
            };
        }

        var raw = response.RawRpcResponse ?? string.Empty;
        var is429 = raw.Contains("429");

        var userMessage = is429
            ? "Лимит airdrop достигнут (доступен 2 раза в день). Попробуйте позже или используйте https://faucet.solana.com"
            : (response.Reason ?? "Не удалось запросить airdrop.");

        return new FaucetResult
        {
            Success = false,
            WalletAddress = walletAddress,
            Amount = 0,
            Message = userMessage
        };
    }

    public async Task<BalanceResult> GetNativeTokenBalance(NativeBalanceRequest request, CancellationToken ct)
    {
        var result = await _rpcClient.GetBalanceAsync(request.WalletAddress);
        if (!result.WasSuccessful)
            throw new Exception(result.Reason);

        return new BalanceResult(
            request.WalletAddress,
            result.Result.Value / 1_000_000_000m,
            "SOL"
        );
    }

    /// <summary>
    /// Получить баланс SPL-токена по адресу кошелька и токена.
    /// </summary>
    public async Task<BalanceResult> GetTokenBalance(BalanceRequest request, CancellationToken ct)
    {
        var owner = new PublicKey(request.WalletAddress);
        var mint = new PublicKey(request.TokenAddress);
        var ata = AssociatedTokenAccountProgram.DeriveAssociatedTokenAccount(owner, mint);

        string symbol = "unknown";
        if (PublicKey.TryFindProgramAddress(
                [
                    "metadata"u8.ToArray(),
                    MetadataProgram.ProgramIdKey.KeyBytes,
                    mint.KeyBytes
                ],
                MetadataProgram.ProgramIdKey,
                out var metadataPda,
                out _))
        {
            var metaInfo = await _rpcClient.GetAccountInfoAsync(metadataPda, commitment: Commitment.Confirmed);
            var metaData = metaInfo.Result?.Value?.Data;
            if (metaData is { Count: > 0 })
            {
                try
                {
                    var s = MetadataAccount.ParseData(metaData).symbol;
                    if (!string.IsNullOrWhiteSpace(s))
                        symbol = s;
                }
                catch
                {
                    // оставляем unknown
                }
            }
        }

        decimal balance = 0m;
        var accInfo = await _rpcClient.GetAccountInfoAsync(ata, commitment: Commitment.Confirmed);
        if (accInfo.Result?.Value is null)
        {
            return new BalanceResult(
                WalletAddress: request.WalletAddress,
                Balance: balance,
                Symbol: symbol
            );
        }

        var bal = await _rpcClient.GetTokenAccountBalanceAsync(ata);
        balance = bal.Result?.Value?.AmountDecimal ?? 0m;

        return new BalanceResult(
            WalletAddress: request.WalletAddress,
            Balance: balance,
            Symbol: symbol
        );
    }
    
    public async Task<TransactionResult> TransferNativeToken(NativeTransferRequest request, CancellationToken ct)
    {
        var wallet = new Wallet(request.Mnemonic);
        var sender = wallet.GetAccount(0);
        var recipient = new PublicKey(request.ToAddress);

        var recent = await _rpcClient.GetLatestBlockHashAsync();
        var tx = new TransactionBuilder()
            .SetRecentBlockHash(recent.Result.Value.Blockhash)
            .SetFeePayer(sender)
            .AddInstruction(SystemProgram.Transfer(
                sender.PublicKey,
                recipient,
                (ulong)(request.Amount * 1_000_000_000)
            ))
            .Build(sender);

        var sendResult = await _rpcClient.SendTransactionAsync(Convert.ToBase64String(tx));
        if (!sendResult.WasSuccessful)
            throw new Exception(sendResult.Reason);

        return new TransactionResult { TransactionHash = sendResult.Result };
    }

    public async Task<CreateTokenResult> CreateTokenWithMetadata(CreateTokenRequest request, CancellationToken ct)
    {
        var expanded = Encoders.Base58.DecodeData(request.PrivateKey);
        if (expanded.Length != 64)
            throw new ArgumentException("Ожидался 64-байтный расширенный приватный ключ (Base58)");

        var pubKeyBytes = expanded[32..];
        var account = new Account(expanded, pubKeyBytes);
        var mintKey = new Account();

        var rentRes = await _rpcClient.GetMinimumBalanceForRentExemptionAsync(TokenProgram.MintAccountDataSize);
        var recent = await _rpcClient.GetLatestBlockHashAsync();
        var blockHash = recent.Result.Value.Blockhash;

        var createMintIx = SystemProgram.CreateAccount(
            account.PublicKey,
            mintKey.PublicKey,
            rentRes.Result,
            TokenProgram.MintAccountDataSize,
            TokenProgram.ProgramIdKey
        );
        var initMintIx = TokenProgram.InitializeMint(
            mintKey.PublicKey,
            (byte)request.Decimals,
            account.PublicKey,
            account.PublicKey
        );
        var ata = AssociatedTokenAccountProgram.DeriveAssociatedTokenAccount(
            account.PublicKey,
            mintKey.PublicKey
        );
        var lamports = request.Supply * (ulong)Math.Pow(10, request.Decimals);
        var mintToIx = TokenProgram.MintTo(
            mintKey.PublicKey,
            ata,
            lamports,
            account.PublicKey,
            new List<PublicKey> { account.PublicKey }
        );
        PublicKey.TryFindProgramAddress(
            new List<byte[]>
                { "metadata"u8.ToArray(), MetadataProgram.ProgramIdKey.KeyBytes, mintKey.PublicKey.KeyBytes },
            MetadataProgram.ProgramIdKey,
            out var metadataAccount,
            out _
        );
        var metadata = new Metadata
        {
            uri = request.MetadataUri,
            // name добавляется в блокчейн, но многие кошельки игнорируют и читают из метадаты
            name = "SpbDotNet Token",
            symbol = "SPBDN",
            sellerFeeBasisPoints = 0,
            creators =
            [
                new Creator(
                    key: account.PublicKey,
                    share: 100,
                    verified: true
                )
            ],
            collection = null,
            uses = null,
            programmableConfig = null
        };
        
        var metadataIx = MetadataProgram.CreateMetadataAccount(
            metadataAccount,
            mintKey.PublicKey,
            account.PublicKey,
            account.PublicKey,
            account.PublicKey,
            metadata,
            TokenStandard.FungibleAsset,
            true,
            true
        );
        var createAtaIx = AssociatedTokenAccountProgram.CreateAssociatedTokenAccount(
            account.PublicKey,
            account.PublicKey,
            mintKey.PublicKey
        );

        var tx = new TransactionBuilder()
            .SetRecentBlockHash(blockHash)
            .SetFeePayer(account.PublicKey)
            .AddInstruction(createMintIx)
            .AddInstruction(initMintIx)
            .AddInstruction(createAtaIx)
            .AddInstruction(mintToIx)
            .AddInstruction(metadataIx)
            .Build(new List<Account> { account, mintKey });

        var result = await _rpcClient.SendTransactionAsync(Convert.ToBase64String(tx));
        if (!result.WasSuccessful)
            throw new Exception(result.Reason);

        return new CreateTokenResult
        {
            MintAddress = mintKey.PublicKey.ToString(),
            Ata = ata.Key,
            Supply = request.Supply,
            Decimals = request.Decimals,
            Authority = account.PublicKey.Key,
            TxHash = result.Result
        };
    }
}