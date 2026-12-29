using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.InteractiveBrokers.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for InteractiveBrokers.
/// </summary>
public interface IInteractiveBrokersOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached InteractiveBrokers client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
