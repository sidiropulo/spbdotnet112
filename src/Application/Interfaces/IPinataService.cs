using Domain.DTO.Pinata;

namespace Application.Interfaces;

public interface IPinataService
{
    /// <summary>
    /// Загрузить файл Pinata (v3).
    /// </summary>
    /// <param name="fileStream">Поток файла</param>
    /// <param name="fileName">Имя файла для метаданных/отображения.</param>
    /// <param name="networkType">Сеть размещения: <c>public</c> или <c>private</c>.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Результат загрузки</returns>
    Task<UploadFileResult> AddFile(Stream fileStream, string fileName, NetworkType networkType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удалить файл по внутреннему <c>id</c> Pinata (v3).
    /// </summary>
    /// <param name="network">Сеть: <c>public</c> или <c>private</c>.</param>
    /// <param name="id">Внутренний идентификатор Pinata (не CID).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns><c>true</c>, если удаление прошло успешно.</returns>
    Task<bool> DeleteFile(string network, string id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Удалить по CID (устаревший endpoint).
    /// </summary>
    /// <param name="cid">Контент-идентификатор IPFS.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns><c>true</c>, если удаление прошло успешно.</returns>
    [Obsolete("Obsolete in Pinata API")]
    Task<bool> DeleteFile(string cid, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Сформировать публичный gateway URL по CID.
    /// </summary>
    /// <param name="cid">Контент-идентификатор IPFS.</param>
    /// <returns>Полный URL вида <c>https://gateway.pinata.cloud/ipfs/{cid}</c>.</returns>
    string GetGatewayUrl(string cid);
}