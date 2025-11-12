using Domain.DTO.Base;

namespace Domain.DTO.Solana;

public sealed record  NativeTransferRequest(string ToAddress, decimal Amount, string Mnemonic) : NativeTransferRequestBase(ToAddress, Amount);