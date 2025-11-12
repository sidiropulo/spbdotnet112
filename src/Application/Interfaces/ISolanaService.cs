using Domain.DTO.Solana;

namespace Application.Interfaces;

public interface ISolanaService : IBlockchainService<NativeTransferRequest> 
{
    Task<CreateTokenResult> CreateTokenWithMetadata(CreateTokenRequest request, CancellationToken ct = default);
}