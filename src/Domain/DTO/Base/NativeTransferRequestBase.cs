namespace Domain.DTO.Base;

public abstract record NativeTransferRequestBase(string ToAddress, decimal Amount);