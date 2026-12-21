using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;
using CoinGecko.Api.Serialization;
using CoinGecko.Api.Serialization.JsonApi;

namespace CoinGecko.Api.Internal;

/// <summary>GET + deserialize helpers shared by the sub-clients.</summary>
internal static class HttpClientJsonExtensions
{
    /// <summary>Reads a bare JSON body.</summary>
    public static Task<T> GetJsonAsync<T>(
        this HttpClient http, string uri, JsonTypeInfo<T> typeInfo, CancellationToken ct, CoinGeckoPlan? requiredPlan = null)
        where T : class
        => SendAsync(http, uri, typeInfo, ResponseEnvelope.Bare, requiredPlan, ct);

    /// <summary>Reads the <c>data</c> of a JSON:API envelope, resolving <c>included</c> resources into its relationships.</summary>
    public static async Task<T> GetDataAsync<T>(
        this HttpClient http, string uri, JsonTypeInfo<JsonApiResponse<T>> typeInfo, CancellationToken ct, CoinGeckoPlan? requiredPlan = null)
        where T : class
    {
        var envelope = await SendAsync(http, uri, typeInfo, ResponseEnvelope.JsonApi, requiredPlan, ct).ConfigureAwait(false);
        return Unwrap(envelope);
    }

    /// <summary>Reads one page of a cursor-paginated JSON:API endpoint.</summary>
    public static async Task<CursorPage<T>> GetCursorPageAsync<T>(
        this HttpClient http, string uri, JsonTypeInfo<JsonApiResponse<T[]>> typeInfo, CancellationToken ct, CoinGeckoPlan? requiredPlan = null)
    {
        var envelope = await SendAsync(http, uri, typeInfo, ResponseEnvelope.JsonApi, requiredPlan, ct).ConfigureAwait(false);
        return new CursorPage<T>(Unwrap(envelope), envelope.Meta?["next_cursor"]?.GetValue<string>());
    }

    private static T Unwrap<T>(JsonApiResponse<T> envelope) where T : class
    {
        var data = envelope.Data ?? throw new InvalidOperationException("JSON:API envelope had null data.");
        IncludedResolver.Resolve(data, envelope.Included);
        return data;
    }

    private static async Task<T> SendAsync<T>(
        HttpClient http, string uri, JsonTypeInfo<T> typeInfo, ResponseEnvelope envelope, CoinGeckoPlan? requiredPlan, CancellationToken ct)
        where T : class
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, uri);
        req.Options.Set(CoinGeckoRequestOptions.Envelope, envelope);
        if (requiredPlan is not null)
        {
            req.Options.Set(CoinGeckoRequestOptions.RequiredPlan, requiredPlan);
        }

        using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync(typeInfo, ct).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"CoinGecko returned empty body for /{uri.Split('?')[0]}.");
    }
}
