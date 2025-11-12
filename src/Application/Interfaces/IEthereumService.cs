using Domain.DTO.Common;
using Domain.DTO.Ethereum;

namespace Application.Interfaces;

public interface IEthereumService : IBlockchainService<NativeTransferRequest>
{
    Task<TransactionResult> SwapEth(string toAddress, string tokenAddress, decimal ethAmount);
}