using System.ComponentModel;
using Application.Interfaces;
using Domain.DTO.Pinata;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Web.Api.Models;

namespace Web.Api.Controllers.IPFS;

[ApiController]
[Route("api/[controller]")]
public class PinataController(IPinataService pinata) : ControllerBase
{
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [SwaggerOperation(
        OperationId = "Pinata_Upload",
        Summary = "Загрузить файл в IPFS (Pinata v3)",
        Description = "Принимает multipart/form-data и возвращает результат загрузки"
    )]
    [ProducesResponseType(typeof(UploadFileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Upload(
        [FromForm] FileToUpload fileModel,
        [FromForm, DefaultValue(NetworkType.Public)] NetworkType networkType = NetworkType.Public,
        CancellationToken ct = default)
    {
        await using var stream = fileModel.FormFile.OpenReadStream();
        return Ok(await pinata.AddFile(stream, fileModel.FormFile.FileName, networkType, ct));
    }

    [HttpDelete("delete/id/{id}")]
    [SwaggerOperation(
        OperationId = "Pinata_DeleteById",
        Summary = "Удалить файл (v3, по id)",
        Description = "Удаляет файл в указанной сети (public/private) по внутреннему идентификатору Pinata."
    )]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(
        [FromRoute] string id,
        [FromQuery, DefaultValue("public")] string network = "public",
        CancellationToken ct = default)
    {
        return Ok(await pinata.DeleteFile(network: network, id: id, cancellationToken: ct));
    }

    [HttpDelete("delete/cid/{cid}")]
    [Obsolete("delete by cid obsolete in Pinata API")]
    [SwaggerOperation(
        OperationId = "Pinata_DeleteByCid_Obsolete",
        Summary = "Удалить по CID (устарело в Pinata API)",
        Description = "Поддерживается для совместимости.  Лучше использовать удаление через v3/files."
    )]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteByCid([FromRoute] string cid, CancellationToken ct = default)
    {
        return Ok(await pinata.DeleteFile(cid, ct));
    }

    [HttpGet("url/{cid}")]
    [SwaggerOperation(
        OperationId = "Pinata_GetGatewayUrl",
        Summary = "Сформировать gateway URL",
        Description = "По CID возвращает готовую публичную ссылку для доступа к контенту в Pinata."
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public IActionResult GetUrl([FromRoute] string cid)
    {
        return Ok(new { cid, url = pinata.GetGatewayUrl(cid) });
    }
}
