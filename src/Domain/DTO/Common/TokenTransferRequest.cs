namespace Domain.DTO.Common;

public record TokenTransferRequest(string TokenAddress, string ToAddress, decimal Amount);