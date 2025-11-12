using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Application.Interfaces;
using Domain.DTO.Pinata;
using Infrastructure.Configurations;
using Microsoft.Extensions.Options;

namespace Infrastructure.Blockchain.Services;

public class PinataService : IPinataService
{
    private readonly HttpClient _http;
    private readonly string _uploadUrl;
    private readonly string _groupIdPublic;
    
    public PinataService(HttpClient http, IOptions<PinataSettings> opts)
    {
        var settings = opts.Value;
        _http = http;
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.JwtToken);
        _http.BaseAddress = new Uri(settings.BaseUrl);
        
        _groupIdPublic = settings.GroupId.Public;
        _uploadUrl = settings.UploadUrl;
    }

    public async Task<UploadFileResult> AddFile(
        Stream fileStream,
        string fileName,
        NetworkType networkType,
        CancellationToken ct)
    {
        using var form = new MultipartFormDataContent();

        var fileContent = new StreamContent(fileStream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        
        form.Add(fileContent, "file", fileName);
        form.Add(new StringContent(fileName, Encoding.UTF8), "name");
        form.Add(new StringContent(networkType.ToString().ToLowerInvariant(), Encoding.UTF8), "network");
        form.Add(new StringContent(_groupIdPublic, Encoding.UTF8), "group_id");

        using var req = new HttpRequestMessage(HttpMethod.Post, _uploadUrl);
        req.Content = form;
        req.Headers.Authorization = _http.DefaultRequestHeaders.Authorization;

        using var resp = await _http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"Pinata V3 upload failed ({resp.StatusCode}): {body}");
        }

        var result = await resp.Content.ReadFromJsonAsync<PinataUploadResponse>(cancellationToken: ct)
                     ?? throw new InvalidOperationException("Invalid Pinata response");

        return result.Data;
    }

    public async Task<bool> DeleteFile(string network, string id, CancellationToken ct)
    {
        var response = await _http.DeleteAsync($"/v3/files/{network}/{id}", ct);
        return response.IsSuccessStatusCode;
    }

    [Obsolete("Legacy endpoint")]
    public async Task<bool> DeleteFile(string cid, CancellationToken ct)
    {
        var response = await _http.DeleteAsync($"/pinning/unpin/{cid}", ct);
        return response.IsSuccessStatusCode;
    }
    
    public string GetGatewayUrl(string cid)
        => $"https://gateway.pinata.cloud/ipfs/{cid}";
}