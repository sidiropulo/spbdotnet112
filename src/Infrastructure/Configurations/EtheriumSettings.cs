using System.ComponentModel.DataAnnotations;

using JetBrains.Annotations;

namespace Infrastructure.Configurations;

[UsedImplicitly(ImplicitUseKindFlags.Assign, ImplicitUseTargetFlags.WithMembers)]
public class EthereumSettings
{
    public const string ConfigurationSectionName = "Ethereum";
    
    /// <summary>
    /// RPC‑эндпоинт Ethereum‑ноды
    /// </summary>
    [Required(ErrorMessage = "RpcUrl обязателен. (https://chainlist.org/chain/1)")]
    public required string RpcUrl { get; init; }

    /// <summary>
    /// (Опционально) приватный ключ  
    /// Если не указан — будет сгенерирован и закеширован
    /// </summary>
    public string? PrivateKey { get; init; }
}