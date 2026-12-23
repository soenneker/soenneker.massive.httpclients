using Soenneker.Massive.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Massive.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class MassiveOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IMassiveOpenApiHttpClient _httpclient;

    public MassiveOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IMassiveOpenApiHttpClient>(true);
    }

    [Test]
    public void Default()
    {

    }
}
