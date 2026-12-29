using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.InteractiveBrokers.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.InteractiveBrokers.HttpClients;

public sealed class InteractiveBrokersOpenApiHttpClient : IInteractiveBrokersOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://api.ibkr.com";

    public InteractiveBrokersOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(InteractiveBrokersOpenApiHttpClient), (config: _config, baseUrl: _config["InteractiveBrokers:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            string? apiKey = state.config["InteractiveBrokers:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                return new HttpClientOptions { BaseAddress = new Uri(state.baseUrl) };

            string authHeaderName = state.config["InteractiveBrokers:AuthHeaderName"] ?? "Authorization";
            string authHeaderValueTemplate = state.config["InteractiveBrokers:AuthHeaderValueTemplate"] ?? "Bearer {token}";
            string authHeaderValue = authHeaderValueTemplate.Replace("{token}", apiKey, StringComparison.Ordinal);

            return new HttpClientOptions
            {
                BaseAddress = new Uri(state.baseUrl),
                DefaultRequestHeaders = new Dictionary<string, string>
                {
                    {authHeaderName, authHeaderValue},
                }
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(InteractiveBrokersOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(InteractiveBrokersOpenApiHttpClient));
    }
}
