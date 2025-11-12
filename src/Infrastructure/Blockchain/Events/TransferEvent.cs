using Nethereum.ABI.FunctionEncoding.Attributes;

namespace Infrastructure.Blockchain.Events;

[Event("Transfer")]
public class TransferEvent : IEventDTO
{
    [Parameter("address", "_from", 1, true)]
    public string From { get; set; } = string.Empty;

    [Parameter("address", "_to", 2, true)]
    public string To { get; set; } = string.Empty;

    [Parameter("uint256", "_value", 3, false)]
    public System.Numerics.BigInteger Value { get; set; }
}

[Event("TransferFull")]
public record TransferEventFull : IEventDTO
{
    public string? From { get; set; }
    public string? To { get; set; }
    public decimal Amount { get; set; }
    public string? TransactionHash { get; set; }
    public string? Data { get; set; }
    public string? BlockNumber { get; set; }
    public string? TransactionIndex { get; set; }
    public string? LogIndex { get; set; }
    public DateTime TransactionTime { get; set; }
}