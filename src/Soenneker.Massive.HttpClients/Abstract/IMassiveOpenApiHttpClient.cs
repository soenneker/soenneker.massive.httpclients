using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Massive.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Massive.
/// </summary>
public interface IMassiveOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Massive client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
