using System.ComponentModel.DataAnnotations;

using JetBrains.Annotations;

using Microsoft.Extensions.Options;

namespace Infrastructure.Configurations;

[UsedImplicitly(ImplicitUseKindFlags.Assign, ImplicitUseTargetFlags.WithMembers)]
public class PinataSettings
{
    public const string ConfigurationSectionName = "Pinata";
    
    [Required(ErrorMessage = "Pinata:BaseUrl обязателен.")]
    [Url(ErrorMessage = "Pinata:BaseUrl должен быть валидным URL.")]
    public required string BaseUrl { get; init; }

    [Required(ErrorMessage = "Pinata:UploadUrl обязателен.")]
    [Url(ErrorMessage = "Pinata:UploadUrl должен быть валидным URL.")]
    public required string UploadUrl { get; init; }

    [Required]
    [ValidateObjectMembers]
    public required GroupIds GroupId { get; init; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Pinata:JwtToken обязателен.")]
    public required string JwtToken { get; init; }

    public class GroupIds
    {
        [UsedImplicitly]
        [Required(AllowEmptyStrings = true, ErrorMessage = "Pinata:GroupId:Public обязателен. Оставьте пустым, если хотите загружать не в группу")]
        public required string Public { get; init; }
    }
}