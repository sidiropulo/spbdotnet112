using Domain.DTO.Base;

namespace Domain.DTO.Ethereum;

public record NativeTransferRequest(string ToAddress, decimal Amount) : NativeTransferRequestBase(ToAddress, Amount);
